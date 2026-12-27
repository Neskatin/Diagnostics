using System.Diagnostics;
using SecureHive.Diagnostics.Abstractions.Contracts;
using SecureHive.Diagnostics.Abstractions.Extensions;

namespace SecureHive.Diagnostics.Samples.WebApi;

internal static class ApiTelemetryExamples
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
        using var activity = ApiInstrumentation.StartActivity(name: "Api.StartActivity", kind: ActivityKind.Internal);
        activity.SetApiOperationTag("start");
        activity.SetApiTenantBaggage("tenant-42");
    }

    public static void StartActivityWithTypeName()
    {
        using var activity = ApiInstrumentation.StartActivity(typeName: nameof(ApiTelemetryExamples), callerMemberName: nameof(StartActivityWithTypeName));
    }

    public static void StartActivityWithGenericType()
    {
        using var activity = ApiInstrumentation.StartActivity<ApiDiInstrumentation>();
    }

    public static void StartActivityWithType()
    {
        using var activity = ApiInstrumentation.StartActivity(typeof(ApiTelemetryExamples));
    }

    public static void CreateActivityWithName()
    {
        using var activity = ApiInstrumentation.CreateActivity(name: "Api.CreateActivity", kind: ActivityKind.Internal);
        activity.SetApiOperationTag("created-before-start");
        activity?.Start();
    }

    public static void CreateActivityWithTypeName()
    {
        using var activity = ApiInstrumentation.CreateActivity(typeName: nameof(ApiTelemetryExamples), callerMemberName: nameof(CreateActivityWithTypeName));
        activity.SetApiOperationTag("created-before-start");
        activity?.Start();
    }

    public static void CreateActivityWithGenericType()
    {
        using var activity = ApiInstrumentation.CreateActivity<ApiDiInstrumentation>();
        activity.SetApiOperationTag("created-before-start");
        activity?.Start();
    }

    public static void CreateActivityWithType()
    {
        using var activity = ApiInstrumentation.CreateActivity(typeof(ApiTelemetryExamples));
        activity.SetApiOperationTag("created-before-start");
        activity?.Start();
    }

    public static void StartRootActivityWithName()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartRootActivityWithName.parent");
        using var activity = ApiInstrumentation.StartRootActivity(name: "Api.StartRootActivity", kind: ActivityKind.Internal);
    }

    public static void StartRootActivityWithTypeName()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartRootActivityWithTypeName.parent");
        using var activity = ApiInstrumentation.StartRootActivity(typeName: nameof(ApiTelemetryExamples), callerMemberName: nameof(StartRootActivityWithTypeName));
    }

    public static void StartRootActivityWithGenericType()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartRootActivityWithGenericType.parent");
        using var activity = ApiInstrumentation.StartRootActivity<ApiDiInstrumentation>();
    }

    public static void StartRootActivityWithType()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartRootActivityWithType.parent");
        using var activity = ApiInstrumentation.StartRootActivity(typeof(ApiTelemetryExamples));
    }

    public static void StartIgnoredActivityWithName()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartIgnoredActivityWithName.parent");
        using var activity = ApiInstrumentation.StartIgnoredActivity(name: "Api.StartIgnoredActivity", kind: ActivityKind.Internal);
    }

    public static void StartIgnoredActivityWithTypeName()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartIgnoredActivityWithTypeName.parent");
        using var activity = ApiInstrumentation.StartIgnoredActivity(typeName: nameof(ApiTelemetryExamples), callerMemberName: nameof(StartIgnoredActivityWithTypeName));
    }

    public static void StartIgnoredActivityWithGenericType()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartIgnoredActivityWithGenericType.parent");
        using var activity = ApiInstrumentation.StartIgnoredActivity<ApiDiInstrumentation>();
    }

    public static void StartIgnoredActivityWithType()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartIgnoredActivityWithType.parent");
        using var activity = ApiInstrumentation.StartIgnoredActivity(typeof(ApiTelemetryExamples));
    }

    public static void StartIgnoredRootActivityWithName()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartIgnoredRootActivityWithName.parent");
        using var activity = ApiInstrumentation.StartIgnoredRootActivity(name: "Api.StartIgnoredRootActivity", kind: ActivityKind.Internal);
    }

    public static void StartIgnoredRootActivityWithTypeName()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartIgnoredRootActivityWithTypeName.parent");
        using var activity = ApiInstrumentation.StartIgnoredRootActivity(typeName: nameof(ApiTelemetryExamples), callerMemberName: nameof(StartIgnoredRootActivityWithTypeName));
    }

    public static void StartIgnoredRootActivityWithGenericType()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartIgnoredRootActivityWithGenericType.parent");
        using var activity = ApiInstrumentation.StartIgnoredRootActivity<ApiDiInstrumentation>();
    }

    public static void StartIgnoredRootActivityWithType()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.StartIgnoredRootActivityWithType.parent");
        using var activity = ApiInstrumentation.StartIgnoredRootActivity(typeof(ApiTelemetryExamples));
    }

    public static void Failed()
    {
        using var activity = ApiInstrumentation.ActivitySource.StartActivity("Api.Failed");
        activity.Failed();
    }

    public static void FailedWithMessage()
    {
        using var activity = ApiInstrumentation.ActivitySource.StartActivity("Api.FailedWithMessage");
        activity.Failed("Example validation failed");
    }

    public static void FailedWithException()
    {
        using var activity = ApiInstrumentation.ActivitySource.StartActivity("Api.FailedWithException");
        activity.Failed(new InvalidOperationException("Example operation failed"));
    }

    public static void Success()
    {
        using var activity = ApiInstrumentation.ActivitySource.StartActivity("Api.Success");
        activity.Success();
    }

    public static void Unset()
    {
        using var activity = ApiInstrumentation.ActivitySource.StartActivity("Api.Unset");
        activity?.SetStatus(ActivityStatusCode.Ok);
        activity.Unset();
    }

    public static void Link()
    {
        using var original = ApiInstrumentation.ActivitySource.StartActivity("Api.original");
        using var retry = ApiInstrumentation.ActivitySource.StartActivity("Api.retry");
        retry.Link(original, ActivityLinkType.RetryOf);
    }

    public static void MarkAsIrrelevant()
    {
        using var activity = ApiInstrumentation.ActivitySource.StartActivity("Api.MarkAsIrrelevant");
        // Mark an operation as irrelevant once it is known to require no further telemetry.
        activity.MarkAsIrrelevant();
    }

    public static void GetBaggages()
    {
        using var activity = ApiInstrumentation.ActivitySource.StartActivity("Api.baggage");
        activity.SetApiTenantBaggage("tenant-42");
        var baggage = activity.GetBaggages();
        activity?.SetTag("sample.baggage.count", baggage?.Count ?? 0);
    }

    public static void SetParent()
    {
        using var parent = ApiInstrumentation.ActivitySource.StartActivity("Api.parent");
        using var activity = ApiInstrumentation.ActivitySource.CreateActivity("Api.SetParent", ActivityKind.Internal);
        activity.SetParent(parent?.Id, new() { [ApiActivityTags.ApiTenant] = "tenant-42" });
        activity?.Start();
    }

    public static void GetFriendlyName()
    {
        using var activity = ApiInstrumentation.ActivitySource.StartActivity("Api.type-name");
        activity?.SetTag("sample.type", typeof(Dictionary<string, int?[]>).GetFriendlyName());
    }

    public static void Metrics() => ApiInstrumentation.Operations.Add(1);
}
