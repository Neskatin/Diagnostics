using System.Diagnostics;
using System.Runtime.CompilerServices;
using SecureHive.Diagnostics.Abstractions.Contracts;

namespace SecureHive.Diagnostics.Abstractions.Extensions;

public static class ActivitySourceExtensions
{
    private const string RootParentId = "root";

    public static Activity? StartActivity(
        this ActivitySource activitySource, string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        return activitySource.StartActivity($"{typeName}.{callerMemberName}", kind);
    }

    public static Activity? StartActivity<TCallerType>(
        this ActivitySource activitySource,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        return activitySource.StartActivity($"{typeof(TCallerType).GetFriendlyName()}.{callerMemberName}", kind);
    }

    public static Activity? StartActivity(
        this ActivitySource activitySource,
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        return activitySource.StartActivity($"{callerType.GetFriendlyName()}.{callerMemberName}", kind);
    }

    public static Activity? CreateActivity(
        this ActivitySource activitySource,
        string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        return activitySource.CreateActivity($"{typeName}.{callerMemberName}", kind);
    }

    public static Activity? CreateActivity<TCallerType>(
        this ActivitySource activitySource,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        return activitySource.CreateActivity($"{typeof(TCallerType).GetFriendlyName()}.{callerMemberName}", kind);
    }

    public static Activity? CreateActivity(
        this ActivitySource activitySource,
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        return activitySource.CreateActivity($"{callerType.GetFriendlyName()}.{callerMemberName}", kind);
    }

    public static Activity? StartRootActivity(
        this ActivitySource activitySource,
        string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal,
        ActivityLinkType linkType = ActivityLinkType.ContinuationOf
    ) =>
        activitySource.StartRootActivity($"{typeName}.{callerMemberName}", kind, linkType);

    public static Activity? StartRootActivity<TCallerType>(
        this ActivitySource activitySource,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal,
        ActivityLinkType linkType = ActivityLinkType.ContinuationOf
    ) =>
        activitySource.StartRootActivity($"{typeof(TCallerType).GetFriendlyName()}.{callerMemberName}", kind, linkType);

    public static Activity? StartRootActivity(
        this ActivitySource activitySource,
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal,
        ActivityLinkType linkType = ActivityLinkType.ContinuationOf
    ) =>
        activitySource.StartRootActivity($"{callerType.GetFriendlyName()}.{callerMemberName}", kind, linkType);

    public static Activity? StartRootActivity(
        this ActivitySource activitySource,
        string name,
        ActivityKind kind = ActivityKind.Internal,
        ActivityLinkType linkType = ActivityLinkType.ContinuationOf
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        return StartLinkedRootActivity(activitySource, name, kind, linkType);
    }

    public static Activity? StartIgnoredActivity(
        this ActivitySource activitySource,
        string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    ) =>
        activitySource.StartIgnoredActivity($"{typeName}.{callerMemberName}", kind);

    public static Activity? StartIgnoredActivity<TCallerType>(
        this ActivitySource activitySource,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    ) =>
        activitySource.StartIgnoredActivity($"{typeof(TCallerType).GetFriendlyName()}.{callerMemberName}", kind);

    public static Activity? StartIgnoredActivity(
        this ActivitySource activitySource,
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    ) =>
        activitySource.StartIgnoredActivity($"{callerType.GetFriendlyName()}.{callerMemberName}", kind);

    public static Activity? StartIgnoredActivity(
        this ActivitySource activitySource,
        string name,
        ActivityKind kind = ActivityKind.Internal
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        var current = Activity.Current;
        if (current is null)
            return activitySource.StartIgnoredRootActivity(name, kind);

        var context = new ActivityContext(
            current.TraceId,
            current.SpanId,
            ActivityTraceFlags.None,
            current.TraceStateString,
            current.HasRemoteParent
        );

        var activity = activitySource.StartActivity(
            name,
            kind,
            context,
            links: [CreateLink(current, ActivityLinkType.ContinuationOf)]
        );

        activity.MarkAsIrrelevant();

        return activity;
    }

    public static Activity? StartIgnoredRootActivity(
        this ActivitySource activitySource,
        string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    ) =>
        activitySource.StartIgnoredRootActivity($"{typeName}.{callerMemberName}", kind);

    public static Activity? StartIgnoredRootActivity<TCallerType>(
        this ActivitySource activitySource,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    ) =>
        activitySource.StartIgnoredRootActivity($"{typeof(TCallerType).GetFriendlyName()}.{callerMemberName}", kind);

    public static Activity? StartIgnoredRootActivity(
        this ActivitySource activitySource,
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    ) =>
        activitySource.StartIgnoredRootActivity($"{callerType.GetFriendlyName()}.{callerMemberName}", kind);

    public static Activity? StartIgnoredRootActivity(
        this ActivitySource activitySource,
        string name,
        ActivityKind kind = ActivityKind.Internal
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        var activity = StartLinkedRootActivity(activitySource, name, kind, ActivityLinkType.ContinuationOf);

        activity.MarkAsIrrelevant();

        return activity;
    }

    private static Activity? StartLinkedRootActivity(
        ActivitySource activitySource,
        string name,
        ActivityKind kind,
        ActivityLinkType linkType
    )
    {
        var previous = Activity.Current;
        Activity? activity;

        // Create without an ambient or explicit parent so samplers treat the activity as a root.
        Activity.Current = null;
        try
        {
            activity = activitySource.CreateActivity(
                name,
                kind,
                parentContext: default,
                links: previous is null ? null : [CreateLink(previous, linkType)],
                idFormat: ActivityIdFormat.W3C
            );
        }
        finally
        {
            Activity.Current = previous;
        }

        if (activity is null)
            return null;

        // Start with the previous activity as current so that stopping restores it. A parent ID that is not a
        // W3C ID keeps Start from adopting the previous activity, while ParentSpanId stays unset for exporters.
        if (previous is not null)
            activity.SetParentId(RootParentId);

        return activity.Start();
    }

    private static ActivityLink CreateLink(Activity activity, ActivityLinkType linkType) =>
        new(activity.Context, new() { { TagConstant.LinkType, linkType.ToString() } });
}
