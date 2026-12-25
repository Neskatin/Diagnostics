using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SecureHive.Diagnostics.Samples.Shared;

public sealed class StorageSampleService(
    IServiceProvider services,
    IConfiguration configuration,
    ILogger<StorageSampleService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            foreach (var store in StorageSampleRegistration.Stores)
            {
                if (store != "sqlite" && configuration.GetConnectionString(store) is null)
                    continue;

                await using var scope = services.CreateAsyncScope();
                var sample = scope.ServiceProvider.GetRequiredKeyedService<IStorageSample>(store);
                using var activity = StorageInstrumentation.StartActivity(name: $"{store}.Cycle");
                try
                {
                    var id = await sample.InsertAsync(stoppingToken);
                    try
                    {
                        await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                        var value = await sample.ReadAsync(id, stoppingToken);
                        logger.LogInformation("{Store} sample read completed. Found: {Found}", store, value is not null);
                        await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                    }
                    finally
                    {
                        // Give cleanup a bounded opportunity even during graceful shutdown.
                        using var cleanup = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                        await sample.DeleteAsync(id, cleanup.Token);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception exception)
                {
                    activity?.SetStatus(System.Diagnostics.ActivityStatusCode.Error, exception.Message);
                    logger.LogWarning(exception, "{Store} sample cycle failed", store);
                }

                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }

            await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
        }
    }
}
