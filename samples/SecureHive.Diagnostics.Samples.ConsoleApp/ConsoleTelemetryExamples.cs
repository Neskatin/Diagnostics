using System.Diagnostics;
using SecureHive.Diagnostics.Abstractions.Contracts;
using SecureHive.Diagnostics.Abstractions.Extensions;

namespace SecureHive.Diagnostics.Samples.ConsoleApp;

internal static class ConsoleTelemetryExamples
{
    public static void RunAll()
    {
        StartActivityWithName();
        StartActivityWithTypeName();
        StartActivityWithGenericType();
        StartActivityWithType();
        CreateActivityWithName();
        CreateActivityWithTypeName();
        CreateActivityWithGenericType();
        CreateActivityWithType();
        StartRootActivityWithName();
        StartRootActivityWithTypeName();
        StartRootActivityWithGenericType();
        StartRootActivityWithType();
        StartIgnoredActivityWithName();
        StartIgnoredActivityWithTypeName();
        StartIgnoredActivityWithGenericType();
        StartIgnoredActivityWithType();
        StartIgnoredRootActivityWithName();
        StartIgnoredRootActivityWithTypeName();
        StartIgnoredRootActivityWithGenericType();
        StartIgnoredRootActivityWithType();
        Failed();
        FailedWithMessage();
        FailedWithException();
        Success();
        Unset();
        Link();
        MarkAsIrrelevant();
        GetBaggages();
        SetParent();
        GetFriendlyName();
        Metrics();
    }

    public static void StartActivityWithName()
    {
        using var activity = ConsoleInstrumentation.StartActivity(name: "Console.StartActivity", kind: ActivityKind.Internal);
        activity.SetConsoleOperationTag("start");
        activity.SetConsoleTenantBaggage("tenant-42");
    }

    public static void StartActivityWithTypeName()
    {
        using var activity = ConsoleInstrumentation.StartActivity(typeName: nameof(ConsoleSampleService), callerMemberName: nameof(StartActivityWithTypeName));
    }

    public static void StartActivityWithGenericType()
    {
        using var activity = ConsoleInstrumentation.StartActivity<ConsoleSampleService>();
    }

    public static void StartActivityWithType()
    {
        using var activity = ConsoleInstrumentation.StartActivity(typeof(ConsoleSampleService));
    }

    public static void CreateActivityWithName()
    {
        using var activity = ConsoleInstrumentation.CreateActivity(name: "Console.CreateActivity", kind: ActivityKind.Internal);
        activity.SetConsoleOperationTag("created-before-start");
        activity?.Start();
    }

    public static void CreateActivityWithTypeName()
    {
        using var activity = ConsoleInstrumentation.CreateActivity(typeName: nameof(ConsoleSampleService), callerMemberName: nameof(CreateActivityWithTypeName));
        activity.SetConsoleOperationTag("created-before-start");
        activity?.Start();
    }

    public static void CreateActivityWithGenericType()
    {
        using var activity = ConsoleInstrumentation.CreateActivity<ConsoleSampleService>();
        activity.SetConsoleOperationTag("created-before-start");
        activity?.Start();
    }

    public static void CreateActivityWithType()
    {
        using var activity = ConsoleInstrumentation.CreateActivity(typeof(ConsoleSampleService));
        activity.SetConsoleOperationTag("created-before-start");
        activity?.Start();
    }

    public static void StartRootActivityWithName()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartRootActivityWithName.parent");
        using var activity = ConsoleInstrumentation.StartRootActivity(name: "Console.StartRootActivity", kind: ActivityKind.Internal);
    }

    public static void StartRootActivityWithTypeName()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartRootActivityWithTypeName.parent");
        using var activity = ConsoleInstrumentation.StartRootActivity(typeName: nameof(ConsoleSampleService), callerMemberName: nameof(StartRootActivityWithTypeName));
    }

    public static void StartRootActivityWithGenericType()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartRootActivityWithGenericType.parent");
        using var activity = ConsoleInstrumentation.StartRootActivity<ConsoleSampleService>();
    }

    public static void StartRootActivityWithType()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartRootActivityWithType.parent");
        using var activity = ConsoleInstrumentation.StartRootActivity(typeof(ConsoleSampleService));
    }

    public static void StartIgnoredActivityWithName()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartIgnoredActivityWithName.parent");
        using var activity = ConsoleInstrumentation.StartIgnoredActivity(name: "Console.StartIgnoredActivity", kind: ActivityKind.Internal);
    }

    public static void StartIgnoredActivityWithTypeName()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartIgnoredActivityWithTypeName.parent");
        using var activity = ConsoleInstrumentation.StartIgnoredActivity(typeName: nameof(ConsoleSampleService), callerMemberName: nameof(StartIgnoredActivityWithTypeName));
    }

    public static void StartIgnoredActivityWithGenericType()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartIgnoredActivityWithGenericType.parent");
        using var activity = ConsoleInstrumentation.StartIgnoredActivity<ConsoleSampleService>();
    }

    public static void StartIgnoredActivityWithType()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartIgnoredActivityWithType.parent");
        using var activity = ConsoleInstrumentation.StartIgnoredActivity(typeof(ConsoleSampleService));
    }

    public static void StartIgnoredRootActivityWithName()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartIgnoredRootActivityWithName.parent");
        using var activity = ConsoleInstrumentation.StartIgnoredRootActivity(name: "Console.StartIgnoredRootActivity", kind: ActivityKind.Internal);
    }

    public static void StartIgnoredRootActivityWithTypeName()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartIgnoredRootActivityWithTypeName.parent");
        using var activity = ConsoleInstrumentation.StartIgnoredRootActivity(typeName: nameof(ConsoleSampleService), callerMemberName: nameof(StartIgnoredRootActivityWithTypeName));
    }

    public static void StartIgnoredRootActivityWithGenericType()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartIgnoredRootActivityWithGenericType.parent");
        using var activity = ConsoleInstrumentation.StartIgnoredRootActivity<ConsoleSampleService>();
    }

    public static void StartIgnoredRootActivityWithType()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.StartIgnoredRootActivityWithType.parent");
        using var activity = ConsoleInstrumentation.StartIgnoredRootActivity(typeof(ConsoleSampleService));
    }

    public static void Failed()
    {
        using var activity = ConsoleInstrumentation.ActivitySource.StartActivity("Console.Failed");
        activity.Failed();
    }

    public static void FailedWithMessage()
    {
        using var activity = ConsoleInstrumentation.ActivitySource.StartActivity("Console.FailedWithMessage");
        activity.Failed("Example validation failed");
    }

    public static void FailedWithException()
    {
        using var activity = ConsoleInstrumentation.ActivitySource.StartActivity("Console.FailedWithException");
        activity.Failed(new InvalidOperationException("Example operation failed"));
    }

    public static void Success()
    {
        using var activity = ConsoleInstrumentation.ActivitySource.StartActivity("Console.Success");
        activity.Success();
    }

    public static void Unset()
    {
        using var activity = ConsoleInstrumentation.ActivitySource.StartActivity("Console.Unset");
        activity?.SetStatus(ActivityStatusCode.Ok);
        activity.Unset();
    }

    public static void Link()
    {
        using var original = ConsoleInstrumentation.ActivitySource.StartActivity("Console.original");
        using var retry = ConsoleInstrumentation.ActivitySource.StartActivity("Console.retry");
        retry.Link(original, ActivityLinkType.RetryOf);
    }

    public static void MarkAsIrrelevant()
    {
        using var activity = ConsoleInstrumentation.ActivitySource.StartActivity("Console.MarkAsIrrelevant");
        // Mark an operation as irrelevant once it is known to require no further telemetry.
        activity.MarkAsIrrelevant();
    }

    public static void GetBaggages()
    {
        using var activity = ConsoleInstrumentation.ActivitySource.StartActivity("Console.baggage");
        activity.SetConsoleTenantBaggage("tenant-42");
        var baggage = activity.GetBaggages();
        activity?.SetTag("sample.baggage.count", baggage?.Count ?? 0);
    }

    public static void SetParent()
    {
        using var parent = ConsoleInstrumentation.ActivitySource.StartActivity("Console.parent");
        using var activity = ConsoleInstrumentation.ActivitySource.CreateActivity("Console.SetParent", ActivityKind.Internal);
        activity.SetParent(parent?.Id, new() { [ConsoleActivityTags.ConsoleTenant] = "tenant-42" });
        activity?.Start();
    }

    public static void GetFriendlyName()
    {
        using var activity = ConsoleInstrumentation.ActivitySource.StartActivity("Console.type-name");
        activity?.SetTag("sample.type", typeof(Dictionary<string, int?[]>).GetFriendlyName());
    }

    public static void Metrics() => ConsoleInstrumentation.Operations.Add(1);
}
