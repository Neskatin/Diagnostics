using System.Diagnostics;
using System.Runtime.CompilerServices;
using SecureHive.Diagnostics.Abstractions.Contracts;

namespace SecureHive.Diagnostics.Abstractions.Extensions;

public static class ActivitySourceExtensions
{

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
        ActivityKind kind = ActivityKind.Internal
    ) =>
        activitySource.StartRootActivity($"{typeName}.{callerMemberName}", kind);

    public static Activity? StartRootActivity<TCallerType>(
        this ActivitySource activitySource,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    ) =>
        activitySource.StartRootActivity($"{typeof(TCallerType).GetFriendlyName()}.{callerMemberName}", kind);

    public static Activity? StartRootActivity(
        this ActivitySource activitySource,
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    ) =>
        activitySource.StartRootActivity($"{callerType.GetFriendlyName()}.{callerMemberName}", kind);

    public static Activity? StartRootActivity(
        this ActivitySource activitySource,
        string name,
        ActivityKind kind = ActivityKind.Internal
    )
    {
        ArgumentNullException.ThrowIfNull(activitySource);

        var context = new ActivityContext(ActivityTraceId.CreateRandom(), ActivitySpanId.CreateRandom(), ActivityTraceFlags.Recorded);

        return activitySource.StartActivity(
            name,
            kind,
            context,
            links: Activity.Current is null
                ? null
                : [new(Activity.Current.Context, new() { { TagConstant.LinkType, nameof(ActivityLinkType.ContinuationOf) } })]
        );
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

        var context = new ActivityContext(
            Activity.Current?.TraceId ?? ActivityTraceId.CreateRandom(),
            ActivitySpanId.CreateRandom(),
            ActivityTraceFlags.None,
            Activity.Current?.TraceStateString,
            Activity.Current?.HasRemoteParent ?? false
        );

        var activity = activitySource.StartActivity(
            name,
            kind,
            context,
            links: Activity.Current is null
                ? null
                : [new(Activity.Current.Context, new() { { TagConstant.LinkType, nameof(ActivityLinkType.ContinuationOf) } })]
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

        var context = new ActivityContext(
            ActivityTraceId.CreateRandom(),
            ActivitySpanId.CreateRandom(),
            ActivityTraceFlags.None
        );

        var activity = activitySource.StartActivity(
            name,
            kind,
            context,
            links: Activity.Current is null
                ? null
                : [new(Activity.Current.Context, new() { { TagConstant.LinkType, nameof(ActivityLinkType.ContinuationOf) } })]
        );

        activity.MarkAsIrrelevant();

        return activity;
    }
}

