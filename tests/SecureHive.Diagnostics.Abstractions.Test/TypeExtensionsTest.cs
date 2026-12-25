using SecureHive.Diagnostics.Abstractions.Extensions;

namespace SecureHive.Diagnostics.Abstractions.Test;

public sealed class TypeExtensionsTest
{
    [Theory]
    [InlineData(typeof(int), "int")]
    [InlineData(typeof(string), "string")]
    [InlineData(typeof(void), "void")]
    [InlineData(typeof(int?), "int?")]
    [InlineData(typeof(int[,]), "int[,]")]
    [InlineData(typeof(string[][]), "string[][]")]
    [InlineData(typeof(Dictionary<string, List<int?>>), "Dictionary<string, List<int?>>")]
    [InlineData(typeof(DateTime), "DateTime")]
    public void GetFriendlyName_SupportedType_ReturnsReadableName(Type type, string expected)
    {
        // Arrange
        var callerType = type;

        // Act
        var result = callerType.GetFriendlyName();

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetFriendlyName_NullType_ThrowsArgumentNullException()
    {
        // Arrange
        Type type = null!;

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => type.GetFriendlyName());

        // Assert
        Assert.Equal("type", exception.ParamName);
    }
}
