using OpenTelemetry;
using OpenTelemetry.Context.Propagation;

namespace SecureHive.Diagnostics.Test;

public sealed class FilteringBaggagePropagatorTest
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Inject_KeyPredicate_EmitsOnlyAllowedBaggage(bool allowTenant)
    {
        // Arrange
        var propagator = new FilteringBaggagePropagator(key => allowTenant && key == "tenant");
        var baggage = Baggage.Create(new Dictionary<string, string> { ["tenant"] = "example", ["secret"] = "private" });
        var context = new PropagationContext(default, baggage);
        var carrier = new Dictionary<string, string>();

        // Act
        propagator.Inject(context, carrier, (headers, key, value) => headers[key] = value);

        // Assert
        if (allowTenant)
            Assert.Equal("tenant=example", Assert.Single(carrier).Value);
        else
            Assert.Empty(carrier);
        Assert.Equal("private", context.Baggage.GetBaggage("secret"));
    }

    [Fact]
    public void Extract_DisallowedIncomingKey_PreservesIncomingBaggage()
    {
        // Arrange
        var propagator = new FilteringBaggagePropagator(_ => false);
        var carrier = new Dictionary<string, string> { ["baggage"] = "tenant=example" };

        // Act
        var result = propagator.Extract(default, carrier,
            (headers, key) => headers.TryGetValue(key, out var value) ? [value] : []);

        // Assert
        Assert.Equal("example", result.Baggage.GetBaggage("tenant"));
        Assert.Contains("baggage", propagator.Fields);
    }
}
