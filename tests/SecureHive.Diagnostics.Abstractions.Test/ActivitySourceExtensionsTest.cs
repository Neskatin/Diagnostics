using System.Diagnostics;
using SecureHive.Diagnostics.Abstractions.Extensions;

namespace SecureHive.Diagnostics.Abstractions.Test;

public sealed class ActivitySourceExtensionsTest
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void StartActivity_TraceMode_PreservesExpectedTraceRelationship(bool root, bool ignored)
    {
        // Arrange
        using var source = new ActivitySource(Guid.NewGuid().ToString());
        using var listener = new ActivityListener
        {
            ShouldListenTo = candidate => ReferenceEquals(candidate, source),
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded
        };
        ActivitySource.AddActivityListener(listener);
        using var parent = new Activity("parent").Start();

        // Act
        using var activity = (root, ignored) switch
        {
            (true, true) => source.StartIgnoredRootActivity("operation", ActivityKind.Consumer),
            (true, false) => source.StartRootActivity("operation", ActivityKind.Consumer),
            (false, true) => source.StartIgnoredActivity("operation", ActivityKind.Consumer),
            _ => source.StartActivity("operation", ActivityKind.Consumer)
        };

        // Assert
        Assert.NotNull(activity);
        Assert.Equal(ActivityKind.Consumer, activity.Kind);
        Assert.Equal(!ignored, activity.Recorded);
        Assert.Equal(!ignored, activity.IsAllDataRequested);
        Assert.Equal(!root, activity.TraceId == parent.TraceId);
        if (root || ignored)
            Assert.Equal(parent.Context, Assert.Single(activity.Links).Context);
        else
            Assert.Equal(parent.SpanId, activity.ParentSpanId);
    }

    [Fact]
    public void CreateActivity_GenericCaller_CreatesNamedUnstartedActivity()
    {
        // Arrange
        using var source = new ActivitySource(Guid.NewGuid().ToString());
        using var listener = new ActivityListener
        {
            ShouldListenTo = candidate => ReferenceEquals(candidate, source),
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData
        };
        ActivitySource.AddActivityListener(listener);

        // Act
        using var activity = source.CreateActivity<List<int>>("Read", ActivityKind.Client);

        // Assert
        Assert.NotNull(activity);
        Assert.Equal("List<int>.Read", activity.DisplayName);
        Assert.Equal(default, activity.StartTimeUtc);
        Assert.Equal(ActivityKind.Client, activity.Kind);
    }
}
