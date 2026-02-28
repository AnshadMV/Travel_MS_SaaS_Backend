// File: CoreService.Infrastructure/BackgroundJobs/SubscriptionRenewalJob.cs

using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace CoreService.Infrastructure.BackgroundJobs
{
    public class SubscriptionRenewalJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<SubscriptionRenewalJob> _logger;

        public SubscriptionRenewalJob(
            IServiceScopeFactory scopeFactory,
            ILogger<SubscriptionRenewalJob> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    // ✅ Use IConfiguration directly — same pattern as SubscriptionRepository
                    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                    var connectionString = config.GetConnectionString("Default")!;

                    await using var connection = new SqlConnection(connectionString);
                    await connection.ExecuteAsync(
                        "EXEC sp_ProcessExpiredSubscriptions",
                        commandTimeout: 60);

                    _logger.LogInformation("SubscriptionRenewalJob ran at {Time}", DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SubscriptionRenewalJob failed");
                }

                // Run once every 24 hours
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }
    }
}