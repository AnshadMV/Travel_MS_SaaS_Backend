//using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
//using CoreService.Infrastructure.Dapper;
//using Dapper;
//using System.Collections.Generic;
//using System.Reflection.Metadata;
//using System.Text.Json;

//namespace CoreService.WebAPI.Middleware
//{
//    public class TenantVerificationMiddleware(
//        RequestDelegate next
//        )
//    {
//        private readonly RequestDelegate _next = next;

//        private static readonly string[] _whitelistedPaths =
//        [
//            "/api/auth",
//            "/api/tenant/email/send-otp",
//            "/api/tenant/email/verify-otp",
//            "/swagger",
//            "/favicon"
//        ];


//        public async Task InvokeAsync(HttpContext context,DapperContext db)
//        {
//            // Skip if not authenticated
//            if (context.User?.Identity?.IsAuthenticated != true)
//            {
//                await _next(context);
//                return;
//            }

//            var tenantClaim = context.User.FindFirst("tenantId")?.Value;

//            // Platform users (no tenantId) → skip
//            if (string.IsNullOrEmpty(tenantClaim))
//            {
//                await _next(context);
//                return;
//            }

//            // ✅ Use StartsWith instead of exact match
//            var path = context.Request.Path.Value?.ToLower() ?? "";

//            if (_whitelistedPaths.Any(p => path.StartsWith(p)))
//            {
//                await _next(context);
//                return;
//            }

//            // ── 4. Validate tenantId GUID
//            if (!Guid.TryParse(tenantClaim, out var tenantId))
//            {
//                await WriteForbidden(context, "Invalid tenant identifier in token");
//                return;
//            }

//            using var connection = db.CreateConnection();

//            // ── 5. Check tenant exists, active, not deleted, not suspended
//            var tenant = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
//                SELECT IsActive, IsDeleted, IsVerified
//                FROM Tenants
//                WHERE Id = @TenantId",
//                new { TenantId = tenantId });

//            if (tenant == null || (bool)tenant.IsDeleted)
//            {
//                await WriteForbidden(context, "Tenant not found");
//                return;
//            }

//            if (!(bool)tenant.IsActive)
//            {
//                await WriteForbidden(context, "Tenant is inactive or suspended");
//                return;
//            }

//            // ── 6. ✅ IsVerified check — ONLY for non-whitelisted paths
//            if (!(bool)tenant.IsVerified)
//            {
//                await WriteForbidden(context,
//                    "Tenant is not verified. Contact platform admin.");
//                return;
//            }

//            await _next(context);
//        }
//        private static async Task WriteForbidden(HttpContext context, string message)
//        {
//            context.Response.StatusCode = 403;
//            context.Response.ContentType = "application/json";

//            var response = GeneralResponseDto<object>.Failure(403, message);
//            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//        }
        
//        private static async Task WriteUnverified(HttpContext context)
//        {
//            context.Response.StatusCode = 403;
//            context.Response.ContentType = "application/json";

//            var response = GeneralResponseDto<object>.Failure(
//                403,
//                "Tenant is not verified. Please verify your email first.");

//            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//        }
//    }
//}