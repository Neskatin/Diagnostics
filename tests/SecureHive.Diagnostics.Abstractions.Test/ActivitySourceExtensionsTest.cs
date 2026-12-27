using System.Diagnostics;
using SecureHive.Diagnostics.Abstractions.Contracts;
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
        Assert.Equal(root ? default : parent.SpanId, activity.ParentSpanId);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void StartRootActivity_AmbientParent_SamplesAsRootAndRestoresCurrent(bool ignored, bool sampled)
    {
        // Arrange
        var sampledParent = new ActivityContext(
            ActivityTraceId.CreateRandom(),
            ActivitySpanId.CreateRandom(),
            ActivityTraceFlags.Recorded
        );
        var sampledTraceId = default(ActivityTraceId);
        using var source = new ActivitySource(Guid.NewGuid().ToString());
        using var listener = new ActivityListener
        {
            ShouldListenTo = candidate => ReferenceEquals(candidate, source),
            Sample = (ref ActivityCreationOptions<ActivityContext> options) =>
            {
                sampledParent = options.Parent;
                sampledTraceId = options.TraceId;
                return sampled ? ActivitySamplingResult.AllDataAndRecorded : ActivitySamplingResult.None;
            }
        };
        ActivitySource.AddActivityListener(listener);
        using var parent = new Activity("parent").Start();

        // Act
        var activity = ignored
            ? source.StartIgnoredRootActivity("operation", ActivityKind.Internal)
            : source.StartRootActivity("operation", ActivityKind.Internal);
        var currentDuringActivity = Activity.Current;
        activity?.Dispose();

        // Assert
        Assert.Equal(default, sampledParent);
        Assert.Equal(sampled, activity is not null);
        Assert.Same(activity ?? parent, currentDuringActivity);
        Assert.Same(parent, Activity.Current);
        if (activity is not null)
            Assert.Equal(sampledTraceId, activity.TraceId);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void StartActivity_NoAmbientParent_HasNoParentSpan(bool root, bool ignored)
    {
        // Arrange
        Activity.Current = null;
        using var source = new ActivitySource(Guid.NewGuid().ToString());
        using var listener = new ActivityListener
        {
            ShouldListenTo = candidate => ReferenceEquals(candidate, source),
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded
        };
        ActivitySource.AddActivityListener(listener);

        // Act
        using var activity = (root, ignored) switch
        {
            (true, true) => source.StartIgnoredRootActivity("operation", ActivityKind.Internal),
            (true, false) => source.StartRootActivity("operation", ActivityKind.Internal),
            (false, true) => source.StartIgnoredActivity("operation", ActivityKind.Internal),
            _ => source.StartActivity("operation", ActivityKind.Internal)
        };

        // Assert
        Assert.NotNull(activity);
        Assert.Equal(default, activity.ParentSpanId);
        Assert.Empty(activity.Links);
        Assert.Equal(!ignored, activity.Recorded);
    }

    [Theory]
    [InlineData(null, ActivityLinkType.ContinuationOf)]
    [InlineData(ActivityLinkType.CausedBy, ActivityLinkType.CausedBy)]
    public void StartRootActivity_LinkType_TagsLinkForEveryOverload(ActivityLinkType? linkType, ActivityLinkType expected)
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
        Func<Activity?>[] starts = linkType is { } type
            ?
            [
                () => source.StartRootActivity(name: "operation", linkType: type),
                () => source.StartRootActivity(typeName: "Worker", linkType: type),
                () => source.StartRootActivity<List<int>>(linkType: type),
                () => source.StartRootActivity(typeof(List<int>), linkType: type)
            ]
            :
            [
                () => source.StartRootActivity(name: "operation"),
                () => source.StartRootActivity(typeName: "Worker"),
                () => source.StartRootActivity<List<int>>(),
                () => source.StartRootActivity(typeof(List<int>))
            ];

        foreach (var start in starts)
        {
            // Act
            using var activity = start();

            // Assert
            Assert.NotNull(activity);
            var link = Assert.Single(activity.Links);
            Assert.Equal(parent.Context, link.Context);
            Assert.Equal(expected.ToString(), Assert.Single(link.Tags!, tag => tag.Key == TagConstant.LinkType).Value);
        }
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
