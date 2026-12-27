using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Trace;

namespace SecureHive.Diagnostics.AspNetCore;

public static class TracerProviderBuilderExtensions
{
    public static TracerProviderBuilder AddAspNetCoreEnrichInstrumentation(
        this TracerProviderBuilder builder,
        Action<Activity, HttpContext> enrich
    )
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(enrich);

        builder.ConfigureServices(services => { services.AddHttpContextAccessor(); });

        builder.AddProcessor(provider =>
            new IdentityEnrichmentActivityProcessor(
                provider.GetRequiredService<IHttpContextAccessor>(),
                enrich
            )
        );

        return builder;
    }
}
