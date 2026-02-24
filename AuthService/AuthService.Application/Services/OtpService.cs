using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.DTOs.OtpDto;
using AuthService.Application.Interfaces.IRepositories;
using AuthService.Application.Interfaces.IServices;

namespace AuthService.Application.Services
{
    public class OtpService(
        IOtpRepository otpRepository,
        IEmailService emailService) : IOtpService
    {
        private readonly IOtpRepository _otpRepo = otpRepository;
        private readonly IEmailService _emailService = emailService;

        // ── TENANTADMIN SENDS OTP TO OWN EMAIL ────────────────────
        public async Task<GeneralResponseDto<SendOtpResponseDto>> SendVerificationOtpAsync(
            Guid userId, Guid tenantId)
        {
            var email = await _otpRepo.GetUserEmailAsync(userId);
            if (email == null)
                throw new ArgumentException("User not found");

            return await GenerateAndSendAsync(userId, email);
        }

        // ── PLATFORM TRIGGERS OTP FOR A TENANT ───────────────────
        public async Task<GeneralResponseDto<SendOtpResponseDto>> PlatformSendVerificationOtpAsync(
            Guid tenantId)
        {
            var admin = await _otpRepo.GetTenantAdminAsync(tenantId);
            if (admin == null)
                throw new ArgumentException("TenantAdmin not found for this tenant");

            return await GenerateAndSendAsync(admin.Value.UserId, admin.Value.Email);
        }

        // ── VERIFY OTP ────────────────────────────────────────────
        public async Task<GeneralResponseDto<string>> VerifyEmailOtpAsync(
            Guid userId, Guid tenantId, VerifyOtpDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Otp) || dto.Otp.Length != 6)
                throw new ArgumentException("OTP must be 6 digits");

            await _otpRepo.VerifyEmailOtpAsync(userId, tenantId, dto.Otp.Trim());

            return GeneralResponseDto<string>.Success(
                200, "Email verified successfully. Tenant is now verified.");
        }

        // ── INTERNAL: GENERATE + SAVE + SEND ─────────────────────
        private async Task<GeneralResponseDto<SendOtpResponseDto>> GenerateAndSendAsync(
            Guid userId, string email)
        {
            var otp = new Random().Next(100000, 999999).ToString();
            var expiresOn = DateTime.UtcNow.AddMinutes(10);

            // Save to DB — SP invalidates old OTPs first
            await _otpRepo.SaveOtpAsync(userId, otp, 3, expiresOn); // 3 = EmailVerification

            // Send email
            await _emailService.SendAsync(
                email,
                "Your Email Verification OTP",
                BuildEmailBody(otp, expiresOn));

            return GeneralResponseDto<SendOtpResponseDto>.Success(
                200,
                "OTP sent successfully. Check your email.",
                new SendOtpResponseDto
                {
                    Email = MaskEmail(email),
                    ExpiresOn = expiresOn
                });
        }

        // ── HELPERS ───────────────────────────────────────────────
        private static string MaskEmail(string email)
        {
            var parts = email.Split('@');
            var local = parts[0];
            var masked = local.Length <= 2 ? local : local[..2] + "***";
            return $"{masked}@{parts[1]}";
        }

        private static string BuildEmailBody(string otp, DateTime expiresOn) => $@"
            <div style='font-family:Arial,sans-serif;max-width:480px;margin:auto;
                        border:1px solid #e0e0e0;border-radius:8px;padding:32px;'>
                <h2 style='color:#1a1a2e;'>Email Verification</h2>
                <p>Use the OTP below to verify your tenant email address.</p>
                <div style='background:#f4f4f4;border-radius:6px;padding:16px;
                            text-align:center;margin:24px 0;'>
                    <span style='font-size:36px;font-weight:bold;
                                 letter-spacing:8px;color:#2563eb;'>{otp}</span>
                </div>
                <p style='color:#666;font-size:13px;'>
                    Expires at <strong>{expiresOn:yyyy-MM-dd HH:mm} UTC</strong> (10 minutes).
                </p>
                <p style='color:#999;font-size:12px;'>
                    If you did not request this, please ignore this email.
                </p>
            </div>";
    }
}