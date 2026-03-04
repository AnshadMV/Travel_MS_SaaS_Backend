using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ApiGateway.WebApi.Health
{
    public class TenantServiceHealthCheck(
    IHttpClientFactory httpClientFactory,
    IConfiguration config) : IHealthCheck
    {
        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var client = httpClientFactory.CreateClient("HealthCheck");
                client.Timeout = TimeSpan.FromSeconds(5);

                var tenantUrl = config["Downstream:TenantService"];
                var response = await client.GetAsync($"{tenantUrl}/tenant/health", cancellationToken);

                if (response.IsSuccessStatusCode)
                    return HealthCheckResult.Healthy("TenantService is reachable");

                return HealthCheckResult.Degraded(
                    $"TenantService returned {(int)response.StatusCode}");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "TenantService is unreachable", ex);
            }
        }
    }

}
