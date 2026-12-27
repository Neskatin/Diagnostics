using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using OpenTelemetry;

namespace SecureHive.Diagnostics.AspNetCore;

internal sealed class IdentityEnrichmentActivityProcessor : BaseProcessor<Activity>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly Action<Activity, HttpContext> _enrich;

    public IdentityEnrichmentActivityProcessor(IHttpContextAccessor httpContextAccessor, Action<Activity, HttpContext> enrich)
    {
        _httpContextAccessor = httpContextAccessor;
        _enrich = enrich;
    }

    public override void OnStart(Activity data)
    {
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (data is null)
            return;

        var context = _httpContextAccessor.HttpContext;

        if (context is null)
            return;

        _enrich(data, context);
    }

    public override void OnEnd(Activity data)
    {
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (data is null)
            return;

        var context = _httpContextAccessor.HttpContext;

        if (context is null)
            return;

        _enrich(data, context);
    }
}

