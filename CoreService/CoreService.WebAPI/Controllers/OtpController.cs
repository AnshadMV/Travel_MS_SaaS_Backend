using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.OtpDto;
using CoreService.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoreService.WebAPI.Controllers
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
            var tenantClaim = User.FindFirst("tenantId")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
                return StatusCode(403, GeneralResponseDto<object>.Failure(403, "Not a tenant user"));

            var result = await _otpService.SendVerificationOtpAsync(CurrentUserId, tenantId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("api/tenant/email/verify-otp")]
        public async Task<IActionResult> VerifyEmailOtp([FromBody] VerifyOtpDto dto)
        {
            var tenantClaim = User.FindFirst("tenantId")?.Value;
            if (string.IsNullOrEmpty(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
                return StatusCode(403, GeneralResponseDto<object>.Failure(403, "Not a tenant user"));

            var result = await _otpService.VerifyEmailOtpAsync(CurrentUserId, tenantId, dto);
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