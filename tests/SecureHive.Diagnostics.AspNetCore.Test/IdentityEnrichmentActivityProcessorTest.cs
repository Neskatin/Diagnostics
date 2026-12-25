using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace SecureHive.Diagnostics.AspNetCore.Test;

public sealed class IdentityEnrichmentActivityProcessorTest
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void Process_HttpContextAvailability_EnrichesOnlyWithContext(bool hasContext, bool start)
    {
        // Arrange
        var context = hasContext ? new DefaultHttpContext() : null;
        var accessor = new HttpContextAccessor { HttpContext = context };
        using var activity = new Activity("operation");
        var calls = new List<(Activity Activity, HttpContext Context)>();
        using var processor = new IdentityEnrichmentActivityProcessor(accessor,
            (data, current) => calls.Add((data, current)));

        // Act
        if (start)
            processor.OnStart(activity);
        else
            processor.OnEnd(activity);

        // Assert
        if (hasContext)
        {
            var call = Assert.Single(calls);
            Assert.Same(activity, call.Activity);
            Assert.Same(context, call.Context);
        }
        else
            Assert.Empty(calls);
    }
}
