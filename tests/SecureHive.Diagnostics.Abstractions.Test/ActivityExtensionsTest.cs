using System.Diagnostics;
using SecureHive.Diagnostics.Abstractions.Extensions;

namespace SecureHive.Diagnostics.Abstractions.Test;

public sealed class ActivityExtensionsTest
{
    [Fact]
    public void Failed_Exception_RecordsErrorAndExceptionEvent()
    {
        // Arrange
        using var activity = new Activity("operation").Start();
        var exception = new InvalidOperationException("failure");

        // Act
        var result = activity.Failed(exception);

        // Assert
        Assert.Same(activity, result);
        Assert.Equal(ActivityStatusCode.Error, activity.Status);
        Assert.Equal("failure", activity.StatusDescription);
        var recorded = Assert.Single(activity.Events);
        Assert.Equal("exception", recorded.Name);
        Assert.Contains(recorded.Tags, tag => tag.Key == "exception.message" && Equals(tag.Value, "failure"));
    }

    [Fact]
    public void Failed_NullException_ThrowsArgumentNullException()
    {
        // Arrange
        using var activity = new Activity("operation");

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => activity.Failed((Exception)null!));

        // Assert
        Assert.Equal("ex", exception.ParamName);
    }

    [Fact]
    public void StatusExtensions_NullActivity_ReturnNull()
    {
        // Arrange
        Activity? activity = null;

        // Act
        Activity?[] results = [activity.Failed(), activity.Failed("failure"), activity.Failed(new Exception()),
            activity.Success(), activity.Unset(), activity.MarkAsIrrelevant(), activity.Link(null), activity.SetParent("parent")];

        // Assert
        Assert.All(results, Assert.Null);
        Assert.Null(activity.GetBaggages());
    }

    [Fact]
    public void StatusExtensions_ExistingActivity_UpdateStatusAndReturnSameInstance()
    {
        // Arrange
        using var activity = new Activity("operation");

        // Act
        var failed = activity.Failed("failure");
        var failedStatus = activity.Status;
        var succeeded = activity.Success();
        var successStatus = activity.Status;
        var unset = activity.Unset();

        // Assert
        Assert.Same(activity, failed);
        Assert.Same(activity, succeeded);
        Assert.Same(activity, unset);
        Assert.Equal(ActivityStatusCode.Error, failedStatus);
        Assert.Equal(ActivityStatusCode.Ok, successStatus);
        Assert.Equal(ActivityStatusCode.Unset, activity.Status);
    }

    [Fact]
    public void GetBaggages_DuplicateAndNullValues_ReturnsLatestNonNullValues()
    {
        // Arrange
        using var activity = new Activity("operation");
        activity.AddBaggage("tenant", "old");
        activity.AddBaggage("tenant", "new");
        activity.AddBaggage("empty", null);

        // Act
        var result = activity.GetBaggages();

        // Assert
        Assert.NotNull(result);
        Assert.Equal("new", Assert.Single(result).Value);
        Assert.True(result.ContainsKey("tenant"));
    }

    [Fact]
    public void GetBaggages_NoBaggage_ReturnsNull()
    {
        // Arrange
        using var activity = new Activity("operation");

        // Act
        var result = activity.GetBaggages();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void SetParent_UnstartedActivity_AssignsParentAndBaggage()
    {
        // Arrange
        using var activity = new Activity("operation");
        using var parent = new Activity("parent").Start();

        // Act
        var result = activity.SetParent(parent.Id, new() { ["tenant"] = "example" });

        // Assert
        Assert.Same(activity, result);
        Assert.Equal(parent.Id, activity.ParentId);
        Assert.Equal("example", activity.GetBaggageItem("tenant"));
    }

    [Fact]
    public void SetParent_StartedActivity_ThrowsInvalidOperationException()
    {
        // Arrange
        using var activity = new Activity("operation").Start();

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => activity.SetParent("parent"));

        // Assert
        Assert.Contains("already started", exception.Message);
    }
    [Fact]
    public void Link_TargetActivity_AddsTypedLinkWithoutChangingParent()
    {
        // Arrange
        using var activity = new Activity("operation").Start();
        using var target = new Activity("target").Start();
        var parentId = activity.ParentId;

        // Act
        var result = activity.Link(target, Contracts.ActivityLinkType.ContinuationOf);

        // Assert
        Assert.Same(activity, result);
        var link = Assert.Single(activity.Links);
        Assert.Equal(target.Context, link.Context);
        Assert.Equal(parentId, activity.ParentId);
        Assert.Contains(link.Tags!, tag => tag.Key == Contracts.TagConstant.LinkType &&
            Equals(tag.Value, Contracts.ActivityLinkType.ContinuationOf));
    }

    [Fact]
    public void MarkAsIrrelevant_RecordedActivity_DisablesRecordingAndDataCollection()
    {
        // Arrange
        using var activity = new Activity("operation");
        activity.ActivityTraceFlags = ActivityTraceFlags.Recorded;
        activity.IsAllDataRequested = true;

        // Act
        var result = activity.MarkAsIrrelevant();

        // Assert
        Assert.Same(activity, result);
        Assert.False(activity.Recorded);
        Assert.False(activity.IsAllDataRequested);
    }
}
