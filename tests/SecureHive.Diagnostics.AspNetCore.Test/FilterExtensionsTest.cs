using Microsoft.AspNetCore.Http;

namespace SecureHive.Diagnostics.AspNetCore.Test;

public sealed class FilterExtensionsTest
{
    [Theory]
    [InlineData("/", true)]
    [InlineData("/HEALTH/", true)]
    [InlineData("/version", true)]
    [InlineData("/config/", true)]
    [InlineData("/favicon.ico", true)]
    [InlineData("/openapi/v1.json", true)]
    [InlineData("/openapi-ui/index.html", true)]
    [InlineData("/swagger/index.html", true)]
    [InlineData("/health/details", false)]
    [InlineData("/swaggerish", false)]
    [InlineData("/openapi-ui-extra", false)]
    [InlineData("/api/orders", false)]
    public void IsDefaultFiltered_RequestPath_FiltersOnlyInfrastructurePaths(string path, bool expected)
    {
        // Arrange
        var context = new DefaultHttpContext();
        context.Request.Path = path;

        // Act
        var result = context.IsDefaultFiltered();

        // Assert
        Assert.Equal(expected, result);
        Assert.Equal(!expected, FilterExtensions.Default(context));
    }

    [Theory]
    [InlineData("GoogleBOT", true, true)]
    [InlineData("Pingdom", false, true)]
    [InlineData("Mozilla/5.0", false, false)]
    [InlineData("", false, false)]
    public void IsSynteticSource_UserAgent_MatchesConfiguredCategories(string agent, bool basic, bool extended)
    {
        // Arrange
        var context = new DefaultHttpContext();
        context.Request.Headers.UserAgent = agent;

        // Act
        var basicResult = context.IsBasicSynteticSource();
        var extendedResult = context.IsExtendedSynteticSource();

        // Assert
        Assert.Equal(basic, basicResult);
        Assert.Equal(extended, extendedResult);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void IsPathMatch_InvalidPattern_ThrowsArgumentException(string? pattern)
    {
        // Arrange
        var context = new DefaultHttpContext();

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(() => context.IsPathMatch(pattern!));

        // Assert
        Assert.Equal("pattern", exception.ParamName);
    }
}
