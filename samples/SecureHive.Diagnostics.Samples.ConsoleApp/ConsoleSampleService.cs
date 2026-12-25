using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SecureHive.Diagnostics.Samples.Shared;

namespace SecureHive.Diagnostics.Samples.ConsoleApp;

internal sealed class ConsoleSampleService(
    ILogger<ConsoleSampleService> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(20));

        do
        {
            ConsoleTelemetryExamples.RunAll();
            using var activity = ConsoleInstrumentation.StartActivity<ConsoleSampleService>();
            activity.SetConsoleOperationTag("heartbeat");
            logger.LogInformation("Console telemetry examples completed at {Timestamp}", DateTimeOffset.UtcNow);
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
