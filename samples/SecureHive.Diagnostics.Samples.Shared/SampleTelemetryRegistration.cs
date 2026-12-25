using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace SecureHive.Diagnostics.Samples.Shared;

public static class SampleTelemetryRegistration
{
    public static void ConfigureOtlp(this IHostApplicationBuilder builder, params string[] instrumentationNames)
    {
        builder.Logging.AddOpenTelemetry(options =>
        {
            options.IncludeFormattedMessage = true;
            options.IncludeScopes = true;
        });

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(builder.Environment.ApplicationName))
            .AddOtelCompliance(key => key.StartsWith("sample.", StringComparison.Ordinal))
            .WithMetrics(metrics => metrics
                .AddMeter(instrumentationNames)
                .AddMeter("Microsoft.EntityFrameworkCore", "Npgsql"))
            .WithTracing(tracing => tracing
                .AddSource(instrumentationNames)
                .AddEntityFrameworkCoreInstrumentation()
                .AddRedisInstrumentation()
                .ConfigureRedisInstrumentation((services, instrumentation) =>
                    services.GetService<CacheConnections>()?.ConfigureInstrumentation(instrumentation)))
            .UseOtlpExporter();
    }
}
