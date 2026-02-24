using AuthService.Application.DTOs.OtpDto;
using AuthService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.WebAPI.Controllers
{
    [ApiController]
    [Authorize]
    public class OtpController(IOtpService otpService) : ControllerBase
    {
        private readonly IOtpService _otpService = otpService;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

        private Guid CurrentTenantId =>
            Guid.Parse(User.FindFirst("tenantId")!.Value);

        // ── POST /api/tenant/email/send-otp ──────────────────────
        // TenantAdmin sends OTP to their own email
        [HttpPost("api/tenant/email/send-otp")]
        public async Task<IActionResult> SendVerificationOtp()
        {
            var result = await _otpService.SendVerificationOtpAsync(
                CurrentUserId, CurrentTenantId);
            return StatusCode(result.StatusCode, result);
        }

        // ── POST /api/tenant/email/verify-otp ────────────────────
        // TenantAdmin submits OTP received in email
        [HttpPost("api/tenant/email/verify-otp")]
        public async Task<IActionResult> VerifyEmailOtp([FromBody] VerifyOtpDto dto)
        {
            var result = await _otpService.VerifyEmailOtpAsync(
                CurrentUserId, CurrentTenantId, dto);
            return StatusCode(result.StatusCode, result);
        }

        // ── POST /api/platform/tenants/{tenantId}/send-verification-otp
        // PlatformSuperAdmin triggers OTP for a specific tenant
        [HttpPost("api/platform/tenants/{tenantId:guid}/send-verification-otp")]
        public async Task<IActionResult> PlatformSendVerificationOtp(Guid tenantId)
        {
            var result = await _otpService.PlatformSendVerificationOtpAsync(tenantId);
            return StatusCode(result.StatusCode, result);
        }
    }
}