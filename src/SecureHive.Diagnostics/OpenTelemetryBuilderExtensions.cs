using OpenTelemetry;
using OpenTelemetry.Context.Propagation;

namespace SecureHive.Diagnostics;

public static class OpenTelemetryBuilderExtensions
{
    public static IOpenTelemetryBuilder AddOtelCompliance(this IOpenTelemetryBuilder builder, Predicate<string> baggageKeyPredicate)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(baggageKeyPredicate);

        Sdk.SetDefaultTextMapPropagator(
            new CompositeTextMapPropagator(
                [
                    new TraceContextPropagator(),
                    new FilteringBaggagePropagator(baggageKeyPredicate)
                ]
            )
        );

        return builder;
    }
}
