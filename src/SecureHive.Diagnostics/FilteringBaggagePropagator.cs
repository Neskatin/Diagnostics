using OpenTelemetry;
using OpenTelemetry.Context.Propagation;

namespace SecureHive.Diagnostics;

internal sealed class FilteringBaggagePropagator(Predicate<string> baggageKeyPredicate) : TextMapPropagator
{
    private readonly BaggagePropagator _inner = new();

    public override ISet<string> Fields => _inner.Fields;

    public override PropagationContext Extract<T>(PropagationContext context, T carrier, Func<T, string, IEnumerable<string>?> getter) =>
        _inner.Extract(context, carrier, getter);

    public override void Inject<T>(PropagationContext context, T carrier, Action<T, string, string> setter)
    {
        var baggage = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var item in context.Baggage)
        {
            if (!baggageKeyPredicate(item.Key))
                continue;

            baggage.Add(item.Key, item.Value);
        }

        _inner.Inject(new(context.ActivityContext, Baggage.Create(baggage)), carrier, setter);
    }
}
