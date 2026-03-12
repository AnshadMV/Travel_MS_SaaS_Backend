namespace ApiGateway.WebApi.Middleware
{
    /// <summary>
    /// Blocks tenant-scoped routes if no X-Tenant-Id header exists.
    /// </summary>
    public class TenantResolutionMiddleware(RequestDelegate next)
    {
        private static readonly string[] _tenantScopedPrefixes =
        [
            "/api/tenant/",
            "/api/marketplace/",
            "/api/bookings/",
            "/api/payments/",
            "/api/erp/"
        ];

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            if (_tenantScopedPrefixes.Any(p => path.StartsWith(p)))
            {
                var tenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();

                if (string.IsNullOrEmpty(tenantId))
                {
                    context.Response.StatusCode = 403;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(
                        """{"success":false,"statusCode":403,"message":"Tenant context required."}""");
                    return;
                }
            }

            await next(context);
        }
    }
}