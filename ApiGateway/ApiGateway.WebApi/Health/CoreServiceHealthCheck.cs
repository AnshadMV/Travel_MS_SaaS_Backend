using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ApiGateway.WebApi.Health
{
    public class CoreServiceHealthCheck(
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

                var coreUrl = config["Downstream:CoreService"];
                var response = await client.GetAsync($"{coreUrl}/core/health", cancellationToken);

                if (response.IsSuccessStatusCode)
                    return HealthCheckResult.Healthy("CoreService is reachable");

                return HealthCheckResult.Degraded(
                    $"CoreService returned {(int)response.StatusCode}");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "CoreService is unreachable", ex);
            }
        }
    }

}
