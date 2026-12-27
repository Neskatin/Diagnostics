# SecureHive.Diagnostics

[![PR Validation](https://github.com/Neskatin/Diagnostics/actions/workflows/pr.yml/badge.svg)](https://github.com/Neskatin/Diagnostics/actions/workflows/pr.yml)
[![Nightly](https://github.com/Neskatin/Diagnostics/actions/workflows/nightly.yml/badge.svg)](https://github.com/Neskatin/Diagnostics/actions/workflows/nightly.yml)
[![Deployment](https://github.com/Neskatin/Diagnostics/actions/workflows/deployment.yml/badge.svg)](https://github.com/Neskatin/Diagnostics/actions/workflows/deployment.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Add application traces and metrics to .NET 11 services with less `ActivitySource` and `Meter` boilerplate. Declare an instrumentation class, register its generated source with OpenTelemetry, and wrap the operations you want to observe.

The library provides:

- A source generator that creates an `ActivitySource`, a `Meter`, and activity creation methods from `[Instrumentation]`.
- Typed tag and baggage setters generated from constants.
- Helpers for activity status, exceptions, parent relationships, and links.
- Optional outgoing baggage filtering and ASP.NET Core request filtering and enrichment.

You still choose the operations to instrument and configure OpenTelemetry collection and export. Installing the package alone does not collect or export telemetry.

## Choose your packages

| Package                               | Install it for                                                                                                                                                                     |
|---------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `SecureHive.Diagnostics`              | Generated instrumentation and tag/baggage setters, activity helpers, and OpenTelemetry baggage configuration. This is the starting point for most consumers.                       |
| `SecureHive.Diagnostics.Abstractions` | Only the attributes, contracts, and handwritten activity extensions. Included transitively by `SecureHive.Diagnostics`; installing it alone does **not** enable source generation. |
| `SecureHive.Diagnostics.AspNetCore`   | Optional HTTP request filters and activity enrichment for ASP.NET Core. Install alongside the main package if you also need generated instrumentation.                             |

The generator ships inside `SecureHive.Diagnostics` as an analyzer; there is no separate generator package to install.

## Quick start: trace an operation and count it

This console example exports traces and metrics to the terminal so you can verify the setup before connecting a telemetry backend.

### 1. Install

In a console project:

```bash
dotnet add package SecureHive.Diagnostics
dotnet add package Microsoft.Extensions.Hosting
dotnet add package OpenTelemetry.Extensions.Hosting
dotnet add package OpenTelemetry.Exporter.Console
```

The OpenTelemetry hosting and exporter packages are application dependencies you add separately. If your project manages package versions centrally, put their versions in `Directory.Packages.props`.

### 2. Declare your instrumentation

Create `OrdersInstrumentation.cs`:

```csharp
using System.Diagnostics.Metrics;
using SecureHive.Diagnostics.Abstractions.Attributes;

namespace Orders;

[Instrumentation]
public static partial class OrdersInstrumentation
{
    public static readonly Counter<long> CompletedOrders;

    static OrdersInstrumentation()
    {
        CompletedOrders = Meter.CreateCounter<long>("orders.completed");
    }
}
```

`Meter`, `ActivitySource`, and `AssemblyName` are generated at compile time. Your class must be **partial, top-level, and non-generic**. A static class is useful for sharing instrumentation throughout a service.

### 3. Register collection and instrument an operation

Replace `Program.cs` with:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Orders;
using SecureHive.Diagnostics.Abstractions.Extensions;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("orders-service"))
    .WithTracing(tracing => tracing
        .AddSource(OrdersInstrumentation.AssemblyName)
        .AddConsoleExporter())
    .WithMetrics(metrics => metrics
        .AddMeter(OrdersInstrumentation.AssemblyName)
        .AddConsoleExporter());

using var host = builder.Build();
await host.StartAsync();

using (var activity = OrdersInstrumentation.StartActivity(name: "orders.place"))
{
    activity?.SetTag("orders.id", "order-123");

    try
    {
        // Replace with the operation you want to measure.
        await Task.Delay(50);
        OrdersInstrumentation.CompletedOrders.Add(1);
        activity.Success();
    }
    catch (Exception exception)
    {
        activity.Failed(exception);
        throw;
    }
}

await host.StopAsync();
```

Run `dotnet run`. The console exporter prints an `orders.place` span with its duration, status, and order ID, plus the `orders.completed` metric. The activity is disposed before the host stops, and the telemetry providers are disposed with the host.

`AddSource` enables collection from the generated `ActivitySource`; `AddMeter` enables collection from the generated `Meter`. Both use `AssemblyName`. The OpenTelemetry service name (`orders-service`) identifies the running service and is configured separately.

**Always dispose activities**, normally with `using`. Activity creation can return `null` if no listener subscribes or sampling declines it. Use `?.` for standard activity APIs; this library's activity extensions and generated setters accept `Activity?` directly. Metrics do not require an active activity.

For an OTLP backend, install `OpenTelemetry.Exporter.OpenTelemetryProtocol` and replace the console exporters with `AddOtlpExporter()` in both pipelines. Configure the endpoint and protocol for your collector through OpenTelemetry configuration, such as `OTEL_EXPORTER_OTLP_ENDPOINT` and `OTEL_EXPORTER_OTLP_PROTOCOL`.

## Name and share instrumentation

By default, `AssemblyName` is the instrumentation class's **namespace** (or the assembly name for a class in the global namespace). `AssemblyPrefix` is derived from that namespace in lowercase with underscores between words, and `AssemblyVersion` comes from the assembly version.

Override the generated identity when you need stable source names independent of namespace changes:

```csharp
[Instrumentation(AssemblyName = "Acme.Orders", AssemblyPrefix = "acme.orders")]
public static partial class OrdersInstrumentation;
```

Keep using the generated `AssemblyName` in `AddSource` and `AddMeter` so registration follows the configured identity. Register every distinct source/meter name your application uses.

To reuse another instrumentation class's source, meter, and identity:

```csharp
[Instrumentation(typeof(OrdersInstrumentation))]
public static partial class PaymentsInstrumentation;
```

Non-static instrumentation classes are also supported: generated activity methods are instance methods and the class implements `IInstrumentation`. The source and meter remain static. Register your class with dependency injection yourself if you use this form.

## Choose how an activity starts

The generated methods support explicit operation names and names derived from a caller type and method:

```csharp
using var named = OrdersInstrumentation.StartActivity(name: "orders.validate");

// Inside OrderService.PlaceAsync, this names the span OrderService.PlaceAsync.
using var inferred = OrdersInstrumentation.StartActivity<OrderService>();

// Also accepts a runtime Type or an explicit typeName plus callerMemberName.
using var typed = OrdersInstrumentation.StartActivity(typeof(OrderService));
```

Use stable operation names; put identifiers and other per-request values in tags. Use the named `name:` argument to select the explicit-name overload unambiguously.

| Method                     | Use it to                                                                                                                                    |
|----------------------------|----------------------------------------------------------------------------------------------------------------------------------------------|
| `StartActivity`            | Start a child of the current activity, or a new trace if none is active. Defaults to `ActivityKind.Internal`; pass `kind:` for another kind. |
| `CreateActivity`           | Create an unstarted activity so you can set its parent before calling `activity?.Start()`.                                                   |
| `StartRootActivity`        | Start a separate trace and link it to the current activity, if present. Pass `linkType:` to classify the link.                               |
| `StartIgnoredActivity`     | Start an activity and mark it irrelevant by clearing `Recorded` and `IsAllDataRequested`.                                                    |
| `StartIgnoredRootActivity` | Combine the separate-root behavior with the ignored flags.                                                                                   |

For example, a queue worker can give each job its own trace that links back to the worker:

```csharp
using var activity = OrdersInstrumentation.StartRootActivity(
    name: "orders.process_job",
    kind: ActivityKind.Consumer,
    linkType: ActivityLinkType.CausedBy);
```

The link type defaults to `ActivityLinkType.ContinuationOf`.

Ignored activities change recording flags; they are not a general suppression scope for every downstream instrumentation or exporter.

## Generate typed tags and baggage

Use **tags** for data attached to a span. Use **baggage** for context that may travel to downstream services. Declare the keys once and generate setters to avoid repeating strings throughout your application:

```csharp
using SecureHive.Diagnostics.Abstractions.Attributes;

namespace Orders;

[ActivityExtensions]
public static partial class OrderActivityFields
{
    [Tag]
    public const string OrderId = "orders.id";

    [Tag(typeof(int))]
    public const string ItemCount = "orders.item_count";

    [Baggage]
    public const string Tenant = "orders.tenant";
}
```

Use the generated extension methods from the same namespace, or import `Orders`:

```csharp
using var activity = OrdersInstrumentation.StartActivity(name: "orders.place");
activity.SetOrderIdTag("order-123");
activity.SetItemCountTag(3);
activity.SetTenantBaggage("tenant-42");
```

Setter names are **`Set<FieldName>Tag`** and **`Set<FieldName>Baggage`**. The containing class must be top-level, non-generic, and `static partial`; annotated fields must be `const string`. The default value type is `string`; pass `typeof(...)` to generate a typed setter. Multiple attributes can generate overloads for a key.

Setters return the supplied activity for chaining. A null activity is safe, and a null value leaves the existing value unchanged. Non-string baggage values are converted with `ToString()`. Tag setters serialize dictionary values as JSON and materialize supported generic enumerable values as arrays; see the [typed tag examples](samples/SecureHive.Diagnostics.Samples.ConsoleApp/TagActivityTags.cs).

### Native AOT and trimming

The packages support Native AOT and trimming. Only tags that are serialized as JSON, such as `Dictionary<string, string>` or `List<Guid>`, need extra setup: pass a source-generated `JsonSerializerContext` that lists their types.

```csharp
using System.Text.Json.Serialization;

[JsonSerializable(typeof(Dictionary<string, string>))]
internal sealed partial class OrderJsonContext : JsonSerializerContext;

[ActivityExtensions(JsonSerializerContext = typeof(OrderJsonContext))]
public static partial class OrderActivityFields
{
    [Tag(typeof(Dictionary<string, string>))]
    public const string Labels = "orders.labels";
}
```

The context is optional otherwise. Without it, these setters use reflection-based serialization, which causes `IL2026`/`IL3050` warnings and throws in Native AOT applications. A tag type missing from the context throws when its setter runs. The options of the context, such as the naming policy, apply to the tag values.

### Allow only selected baggage keys to leave your process

```csharp
using SecureHive.Diagnostics;

builder.Services.AddOpenTelemetry()
    .AddOtelCompliance(key => key.StartsWith("orders.", StringComparison.Ordinal));
```

Call this once during telemetry startup. It replaces the **process-wide default propagator** with W3C trace context and a filtering baggage propagator. The predicate filters keys when baggage is **injected into outgoing requests**. Incoming extraction still uses the standard baggage propagator; this does not reject incoming baggage or remove local values.

Only allow context you intend to share with downstream services. Never place secrets in baggage.

## Record failures and relationships

Import `SecureHive.Diagnostics.Abstractions.Extensions` for these null-safe activity extensions:

| Extension                       | Behavior                                                                                                                                |
|---------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------|
| `Failed(exception)`             | Sets error status with the exception message and adds the exception to the activity.                                                    |
| `Failed(message)` / `Failed()`  | Sets error status, optionally with a description.                                                                                       |
| `Success()` / `Unset()`         | Sets status to `Ok` / `Unset`.                                                                                                          |
| `Link(otherActivity, linkType)` | Adds a link to another activity, optionally classified with `ActivityLinkType`.                                                         |
| `MarkAsIrrelevant()`            | Clears the recorded flag and disables all-data collection on the activity.                                                              |
| `GetBaggages()`                 | Returns non-null baggage values as a dictionary, or `null` if none exist.                                                               |
| `SetParent(parentId, baggage)`  | Sets a parent and optional baggage on an **unstarted** activity; throws if it has already started and a non-null parent ID is supplied. |

For example, link a retry to the original attempt:

```csharp
using SecureHive.Diagnostics.Abstractions.Contracts;
using SecureHive.Diagnostics.Abstractions.Extensions;

retryActivity.Link(originalActivity, ActivityLinkType.RetryOf);
```

## ASP.NET Core: filter requests and enrich spans

Install the optional helpers and OpenTelemetry HTTP instrumentation in your web project:

```bash
dotnet add package SecureHive.Diagnostics.AspNetCore
dotnet add package OpenTelemetry.Instrumentation.AspNetCore
```

Extend your existing OpenTelemetry registration:

```csharp
using OpenTelemetry.Trace;
using SecureHive.Diagnostics.AspNetCore;

builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation(options =>
        {
            options.Filter = FilterExtensions.Default;
        })
        .AddAspNetCoreEnrichInstrumentation((activity, context) =>
        {
            activity.SetTag("app.request.region",
                context.Request.Headers["X-Region"].ToString());
        }));
```

Keep your `AddSource`, resource, and exporter configuration from the earlier example. Filtering and enrichment are independent; enable either or both.

`FilterExtensions.Default` returns `false` for requests to `/`, `/health`, `/version`, `/config`, `/favicon.ico`, and the `/openapi`, `/openapi-ui`, and `/swagger` path families, as well as requests with a matching basic synthetic user agent. Paths match case-insensitively. Review this before enabling it if your root route is a business endpoint.

For a narrower policy, compose individual predicates. A filter returns **`true` to collect** a request:

```csharp
options.Filter = context => !context.IsAppHealthCheck() && !context.IsAppFavicon();
```

Other available predicates include `IsAppRoot`, `IsAppVersion`, `IsAppConfig`, `IsAppOpenApi`, `IsAppOpenApiUi`, `IsAppSwagger`, `IsBasicSynteticSource`, and `IsExtendedSynteticSource` (the API uses these spellings). `IsPathMatch` accepts a regex pattern or a `Regex` instance for your own routes.

The enrichment processor invokes your callback at **both activity start and end** whenever an `HttpContext` is available. It also applies to child activities during a request. Keep the callback inexpensive and safe to run twice; assigning tags works well. Request identity may only be available later in the request, after authentication middleware has run.

## Troubleshooting

| Symptom                                                     | Check                                                                                                                                                                                                         |
|-------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `ActivitySource`, `Meter`, or generated methods are missing | Install `SecureHive.Diagnostics` in the project declaring the attributed class. Check that analyzers have not been excluded and fix generator diagnostics. Abstractions alone does not contain the generator. |
| `StartActivity` returns `null`                              | Build/start your telemetry host before the operation, register the exact generated `AssemblyName` with `AddSource`, and check sampling.                                                                       |
| Spans exist but never reach the backend                     | Configure an exporter and its destination. Dispose activities before shutting down the provider.                                                                                                              |
| Metrics are missing                                         | Register `AddMeter` as well as `AddSource`, configure a metric exporter, and allow its export interval or a graceful shutdown.                                                                                |
| A generated setter cannot be found                          | Import the declaring namespace and include the `Tag` or `Baggage` suffix, for example `SetOrderIdTag`.                                                                                                        |
| HTTP request spans are missing                              | Check whether your route or user agent matches `FilterExtensions.Default`.                                                                                                                                    |
| A baggage key is not sent downstream                        | Check the outgoing predicate passed to `AddOtelCompliance` and the downstream instrumentation's propagation setup.                                                                                            |

## More examples

- [Console instrumentation](samples/SecureHive.Diagnostics.Samples.ConsoleApp/ConsoleInstrumentation.cs): create a counter from the generated meter.
- [Console telemetry examples](samples/SecureHive.Diagnostics.Samples.ConsoleApp/ConsoleTelemetryExamples.cs): activity overloads, status, links, baggage, and parent assignment.
- [Typed tag declarations](samples/SecureHive.Diagnostics.Samples.ConsoleApp/TagActivityTags.cs): scalar, collection, nullable, and dictionary values.
- [Native AOT sample](samples/SecureHive.Diagnostics.Samples.AotApp/Program.cs): JSON tags with a source-generated context, request enrichment, and OTLP export.
- [Web API sample](samples/SecureHive.Diagnostics.Samples.WebApi/Program.cs): HTTP instrumentation and request enrichment.
- [Shared telemetry setup](samples/SecureHive.Diagnostics.Samples.Shared/SampleTelemetryRegistration.cs): OTLP export and storage instrumentation registration.

## Development

Requires the [.NET SDK](https://dotnet.microsoft.com/download) (pinned in `global.json`) and optionally `make`. Run `make help` to list all targets.

```bash
make restore   # restore local tools and NuGet packages
make build     # build the solution
make test      # run all tests
make aot       # publish and run the Native AOT sample (needs clang or gcc)
make check     # all pre-PR checks: restore, build, test, lint, license
```

The samples run together through the Aspire AppHost, which needs a container runtime such as Docker:

```bash
dotnet run --project samples/SecureHive.Diagnostics.Samples.AppHost
```

- Add package versions only to `Directory.Packages.props`, and commit the `packages.lock.json` files. CI restores in locked mode.
- `make license` checks all packages against `nuget-allowed-types.json`. License texts that need a manual mapping are in `licenses/`.
- [GitVersion](https://gitversion.net) calculates versions from `v`-prefixed tags. Each release bumps the patch version unless a commit message contains `+semver: minor` or `+semver: major`.
- Pushes to `main` that affect the packages publish them to GitHub Packages and tag the release, using the GitHub environment `Diagnostics`.

See [CHANGELOG.md](CHANGELOG.md) for changes, [CONTRIBUTING.md](CONTRIBUTING.md) for development and release checks, and [LICENSE](LICENSE) for license terms.
