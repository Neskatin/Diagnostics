using System.Diagnostics;
using SecureHive.Diagnostics.Abstractions.Contracts;

namespace SecureHive.Diagnostics.Abstractions.Extensions;

public static class ActivityExtensions
{
    public static Activity? Failed(this Activity? activity, Exception ex)
    {
        if (activity is null)
            return activity;

        ArgumentNullException.ThrowIfNull(ex);

        activity.SetStatus(ActivityStatusCode.Error, ex.Message);
        activity.AddException(ex);

        return activity;
    }

    public static Activity? Failed(this Activity? activity, string message)
    {
        if (activity is null)
            return activity;

        activity.SetStatus(ActivityStatusCode.Error, message);

        return activity;
    }

    public static Activity? Failed(this Activity? activity)
    {
        if (activity is null)
            return activity;

        activity.SetStatus(ActivityStatusCode.Error);

        return activity;
    }

    public static Activity? Success(this Activity? activity)
    {
        if (activity is null)
            return activity;

        activity.SetStatus(ActivityStatusCode.Ok);

        return activity;
    }

    public static Activity? Unset(this Activity? activity)
    {
        if (activity is null)
            return activity;

        activity.SetStatus(ActivityStatusCode.Unset);

        return activity;
    }

    public static Activity? Link(this Activity? activity, Activity? toLink, ActivityLinkType? linkType = null)
    {
        if (activity is null || toLink is null)
            return activity;

        if (linkType is not null)
            activity.AddLink(new(toLink.Context, new() { { TagConstant.LinkType, linkType } }));
        else
            activity.AddLink(new(toLink.Context));

        return activity;
    }

    public static Activity? MarkAsIrrelevant(this Activity? activity)
    {
        if (activity is null)
            return null;

        activity.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
        activity.IsAllDataRequested = false;

        return activity;
    }

    public static Dictionary<string, string>? GetBaggages(this Activity? activity)
    {
        if (activity is null)
            return null;

        var baggage = activity.Baggage
            .Where(x => x.Value is not null)
            .GroupBy(x => x.Key)
            .ToDictionary(x => x.Key, x => x.First().Value!);

        return baggage.Count == 0 ? null : baggage;
    }

    public static Activity? SetParent(
        this Activity? activity,
        string? parentId,
        Dictionary<string, string>? baggage = null
    )
    {
        if (activity is null || parentId is null)
            return activity;

        if (activity.StartTimeUtc != default)
            throw new InvalidOperationException("Cannot set parent because the activity is already started");

        activity.SetParentId(parentId);

        if (baggage is null)
            return activity;

        foreach (var (key, value) in baggage)
            activity.SetBaggage(key, value);

        return activity;
    }
}
