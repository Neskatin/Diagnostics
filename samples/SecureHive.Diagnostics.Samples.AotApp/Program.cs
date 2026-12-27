using System.Diagnostics;
using System.Text;
using OpenTelemetry.Exporter;
using OpenTelemetry.Trace;
using SecureHive.Diagnostics;
using SecureHive.Diagnostics.AspNetCore;
using SecureHive.Diagnostics.Samples.AotApp;

// Publish this sample with Native AOT and run it (`make aot`). It sends one request to itself, exports the spans to its
// own OTLP endpoint, and exits with a non-zero code if a check fails.
const string enrichedTag = "sample.enriched_path";
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
var exported = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
var tags = new Dictionary<string, object?>();

var port = GetFreePort();
var baseAddress = new Uri($"http://127.0.0.1:{port}");

var builder = WebApplication.CreateEmptyBuilder(new());
builder.WebHost.UseKestrelCore().UseUrls(baseAddress.ToString());
builder.Services.AddRoutingCore();
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddSource(AotInstrumentation.AssemblyName)
        .AddAspNetCoreInstrumentation(options => options.Filter = context =>
            FilterExtensions.Default(context) && !context.IsPathMatch("^/v1/traces$"))
        .AddAspNetCoreEnrichInstrumentation((activity, context) =>
            activity.SetTag(enrichedTag, context.Request.Path.Value))
        .AddOtlpExporter(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.Endpoint = new(baseAddress, "v1/traces");
        }))
    .AddOtelCompliance(key => key.StartsWith(AotInstrumentation.AssemblyPrefix, StringComparison.Ordinal));

await using var app = builder.Build();

app.MapGet("/sample", () =>
{
    using var activity = AotInstrumentation.StartActivity<Dictionary<string, int?[]>>("Sample");
    activity
        .SetLabelsTag(new() { ["region"] = "eu" })
        .SetIdsTag([Guid.Empty])
        .SetNamesTag(["first", "second"])
        .SetDayBaggage(DayOfWeek.Friday);

    foreach (var (key, value) in activity?.TagObjects ?? [])
        tags[key] = value;

    tags["name"] = activity?.DisplayName;
    tags["day"] = activity?.GetBaggageItem(AotActivityTags.Day);

    return Results.NoContent();
});

app.MapPost("/v1/traces", async (HttpRequest request, CancellationToken cancellationToken) =>
{
    using var body = new MemoryStream();
    await request.Body.CopyToAsync(body, cancellationToken);
    exported.TrySetResult(body.ToArray());

    return Results.Ok();
});

await app.StartAsync(timeout.Token);

using var client = new HttpClient { BaseAddress = baseAddress };
using var response = await client.GetAsync(new Uri("/sample", UriKind.Relative), timeout.Token);
app.Services.GetRequiredService<TracerProvider>().ForceFlush();
var payload = Encoding.UTF8.GetString(await exported.Task.WaitAsync(timeout.Token));

await app.StopAsync(timeout.Token);

(string Name, bool Passed)[] checks =
[
    ("request succeeds", response.IsSuccessStatusCode),
    ("activity name", tags.GetValueOrDefault("name") is "Dictionary<string, int?[]>.Sample"),
    ("JSON dictionary tag", tags.GetValueOrDefault(AotActivityTags.Labels) is """{"region":"eu"}"""),
    ("JSON list tag", tags.GetValueOrDefault(AotActivityTags.Ids) is """["00000000-0000-0000-0000-000000000000"]"""),
    ("array tag", tags.GetValueOrDefault(AotActivityTags.Names) is string[] { Length: 2 }),
    ("baggage", tags.GetValueOrDefault("day") is nameof(DayOfWeek.Friday)),
    ("request enrichment", tags.GetValueOrDefault(enrichedTag) is "/sample"),
    ("OTLP export", payload.Contains(AotActivityTags.Labels, StringComparison.Ordinal)),
];

foreach (var (name, passed) in checks)
    Console.WriteLine($"{(passed ? "PASS" : "FAIL")} {name}");

return checks.All(check => check.Passed) ? 0 : 1;

static int GetFreePort()
{
    using var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
    listener.Start();

    return ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
}
