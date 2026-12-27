using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;

namespace SecureHive.Diagnostics.Abstractions.Contracts;

public interface IInstrumentation
{

    string AssemblyName { get; }


    string AssemblyPrefix { get; }


    string? AssemblyVersion { get; }


    Meter Meter { get; }


    ActivitySource ActivitySource { get; }


    Activity? StartActivity(
        string name,
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartActivity(
        string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartActivity<TCallerType>(
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartActivity(
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? CreateActivity(
        string name,
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? CreateActivity(
        string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? CreateActivity<TCallerType>(
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? CreateActivity(
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartRootActivity(
        string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal,
        ActivityLinkType linkType = ActivityLinkType.ContinuationOf
    );


    Activity? StartRootActivity<TCallerType>(
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal,
        ActivityLinkType linkType = ActivityLinkType.ContinuationOf
    );


    Activity? StartRootActivity(
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal,
        ActivityLinkType linkType = ActivityLinkType.ContinuationOf
    );


    Activity? StartRootActivity(
        string name,
        ActivityKind kind = ActivityKind.Internal,
        ActivityLinkType linkType = ActivityLinkType.ContinuationOf
    );


    Activity? StartIgnoredActivity(
        string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartIgnoredActivity<TCallerType>(
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartIgnoredActivity(
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartIgnoredActivity(
        string name,
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartIgnoredRootActivity(
        string typeName,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartIgnoredRootActivity<TCallerType>(
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartIgnoredRootActivity(
        Type callerType,
        [CallerMemberName] string callerMemberName = "",
        ActivityKind kind = ActivityKind.Internal
    );


    Activity? StartIgnoredRootActivity(
        string name,
        ActivityKind kind = ActivityKind.Internal
    );
}
