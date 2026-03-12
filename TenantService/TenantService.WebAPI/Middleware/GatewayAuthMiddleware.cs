namespace TenantService.WebAPI.Middleware
{
    public class GatewayAuthMiddleware(RequestDelegate next, IConfiguration config)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var secret = context.Request.Headers["X-Gateway-Secret"].FirstOrDefault();
            if (string.IsNullOrEmpty(secret) || secret != config["GatewaySecret"])
            {
                context.Response.StatusCode = 403;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync("""{"success":false,"statusCode":403,"message":"Direct access not allowed."}""");
                return;
            }
            var userId = context.Request.Headers["X-User-Id"].FirstOrDefault();
            var tenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
            var role = context.Request.Headers["X-User-Role"].FirstOrDefault();

            if (!string.IsNullOrEmpty(userId))
            {
                var claims = new List<System.Security.Claims.Claim> { new("userId", userId) };
                if (!string.IsNullOrEmpty(tenantId)) claims.Add(new("tenantId", tenantId));
                if (!string.IsNullOrEmpty(role)) claims.Add(new(System.Security.Claims.ClaimTypes.Role, role));
                context.User = new System.Security.Claims.ClaimsPrincipal(
                    new System.Security.Claims.ClaimsIdentity(claims, "Gateway"));
            }

            await next(context);
        }
    }
}