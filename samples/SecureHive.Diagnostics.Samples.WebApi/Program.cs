using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using SecureHive.Diagnostics.AspNetCore;
using SecureHive.Diagnostics.Samples.Shared;
using SecureHive.Diagnostics.Samples.WebApi;

var builder = WebApplication.CreateBuilder(args);
builder.AddSampleDatabases();
builder.AddStorageSamples();

builder.ConfigureOtlp(ApiInstrumentation.AssemblyName, StorageInstrumentation.AssemblyName);
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation(options => options.Filter = FilterExtensions.Default)
        .AddAspNetCoreEnrichInstrumentation((activity, context) =>
            {
                activity.SetTag("sample.host", "webapi");
                activity.SetTag("sample.request_method", context.Request.Method);
            }
        )
    )
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
    );

var app = builder.Build();
if (args.Contains("--migrate-databases", StringComparer.Ordinal))
{
    await app.Services.MigrateSampleDatabasesAsync();
    await app.DisposeAsync();

    return;
}

app.MapGet("/telemetry", () =>
{
    ApiTelemetryExamples.RunAll();
    return Results.Ok(new { Message = "Telemetry examples completed." });
});

app.MapStorageSamples();

await app.RunAsync();
