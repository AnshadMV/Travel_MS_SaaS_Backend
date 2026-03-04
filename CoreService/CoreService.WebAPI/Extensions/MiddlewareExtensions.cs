// ================================================================
//  MiddlewareExtensions.cs
//  Path: CoreService.WebAPI/Extensions/MiddlewareExtensions.cs
//  Registers: all custom middleware pipeline in correct order
// ================================================================

namespace CoreService.WebAPI.Extensions
{
    using CoreService.WebAPI.Middleware;

    public static class MiddlewareExtensions
    {
        public static WebApplication UseCustomMiddlewares(
            this WebApplication app)
        {
            app.UseMiddleware<GlobalExceptionMiddleware>();         // 1. catch all exceptions

            app.UseAuthentication();                     // 2. decode JWT → User claims
            app.UseMiddleware<GatewayAuthMiddleware>();      // 6. Gateway secret + inject User claims

            app.UseMiddleware<TenantGuardMiddleware>();  // 3. block invalid/suspended/
                                                         //    unverified tenants

            app.UseMiddleware<SubscriptionValidationMiddleware>(); // 4. block expired subscription
            //app.UseMiddleware<TenantVerificationMiddleware>();
            app.UseMiddleware<EmailAuthorizationMiddleware>();     // 5. permission per endpoint

            app.UseAuthorization();                      // 6. [Authorize] attribute
            // ─────────────────────────────────────────────────────────

            return app;
        }
    }
}