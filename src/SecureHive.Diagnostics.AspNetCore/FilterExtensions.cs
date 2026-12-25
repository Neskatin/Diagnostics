using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace SecureHive.Diagnostics.AspNetCore;

public static partial class FilterExtensions
{
    public static readonly Func<HttpContext, bool> Default = context => !context.IsDefaultFiltered();

    public static bool IsDefaultFiltered(this HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.IsBasicSynteticSource())
            return true;

        if (context.IsAppRoot())
            return true;

        if (context.IsAppHealthCheck())
            return true;

        if (context.IsAppVersion())
            return true;

        if (context.IsAppConfig())
            return true;

        if (context.IsAppFavicon())
            return true;

        if (context.IsAppOpenApi())
            return true;

        if (context.IsAppOpenApiUi())
            return true;

        if (context.IsAppSwagger())
            return true;

        return false;
    }

    public static bool IsBasicSynteticSource(this HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        return context.Request.Headers.UserAgent.Any(value =>
            SyntethicSource.Basic.Any(agent => value?.Contains(agent, StringComparison.OrdinalIgnoreCase) == true)
        );
    }

    public static bool IsExtendedSynteticSource(this HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        return context.Request.Headers.UserAgent.Any(value =>
            SyntethicSource.Extended.Any(agent => value?.Contains(agent, StringComparison.OrdinalIgnoreCase) == true)
        );
    }

    public static bool IsPathMatch(this HttpContext context, string pattern)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentException.ThrowIfNullOrWhiteSpace(pattern);

        try
        {
            return Regex.IsMatch(
                context.Request.Path.Value ?? string.Empty, pattern,
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)
            );
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }

    public static bool IsPathMatch(this HttpContext context, Regex regex)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(regex);

        try
        {
            return regex.IsMatch(context.Request.Path.Value ?? string.Empty);
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }

    public static bool IsAppRoot(this HttpContext context) => context.IsPathMatch(RootPathRegex());

    public static bool IsAppHealthCheck(this HttpContext context) => context.IsPathMatch(HealthPathRegex());

    public static bool IsAppVersion(this HttpContext context) => context.IsPathMatch(VersionPathRegex());

    public static bool IsAppConfig(this HttpContext context) => context.IsPathMatch(ConfigPathRegex());

    public static bool IsAppFavicon(this HttpContext context) => context.IsPathMatch(FaviconPathRegex());

    public static bool IsAppOpenApi(this HttpContext context) => context.IsPathMatch(OpenApiPathRegex());

    public static bool IsAppOpenApiUi(this HttpContext context) => context.IsPathMatch(OpenApiUiPathRegex());

    public static bool IsAppSwagger(this HttpContext context) => context.IsPathMatch(SwaggerPathRegex());

    [GeneratedRegex("^/$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, 100)]
    private static partial Regex RootPathRegex();

    [GeneratedRegex("^/health/?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, 100)]
    private static partial Regex HealthPathRegex();

    [GeneratedRegex("^/version/?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, 100)]
    private static partial Regex VersionPathRegex();

    [GeneratedRegex("^/config/?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, 100)]
    private static partial Regex ConfigPathRegex();

    [GeneratedRegex(@"^/favicon\.ico$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, 100)]
    private static partial Regex FaviconPathRegex();

    [GeneratedRegex("^/openapi(?:/|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, 100)]
    private static partial Regex OpenApiPathRegex();

    [GeneratedRegex("^/openapi-ui(?:/|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, 100)]
    private static partial Regex OpenApiUiPathRegex();

    [GeneratedRegex("^/swagger(?:/|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, 100)]
    private static partial Regex SwaggerPathRegex();
}

