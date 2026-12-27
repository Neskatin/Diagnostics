using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SecureHive.Diagnostics.Abstractions.Attributes;

namespace SecureHive.Diagnostics.Generators.Test;

public sealed class InstrumentationGeneratorTest
{
    [Theory]
    [InlineData("[Instrumentation] public class Example {}", "SHOTEL001")]
    [InlineData("[Instrumentation] public partial class Example<T> {}", "SHOTEL003")]
    [InlineData("public class Outer { [Instrumentation] public partial class Example {} }", "SHOTEL003")]
    public void Generate_InvalidInstrumentation_ReportsDiagnosticWithoutGeneratingSource(string declaration, string expectedId)
    {
        // Arrange
        var compilation = CreateCompilation(declaration);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new InstrumentationGenerator());

        // Act
        var result = driver.RunGenerators(compilation, TestContext.Current.CancellationToken).GetRunResult();

        // Assert
        Assert.Equal(expectedId, Assert.Single(result.Diagnostics).Id);
        Assert.Empty(result.GeneratedTrees);
    }

    [Theory]
    [InlineData("public partial class Example", true)]
    [InlineData("public static partial class Example", false)]
    public void Generate_ValidInstrumentation_ProducesCompilableTelemetryMembers(string declaration, bool implementsContract)
    {
        // Arrange
        var compilation = CreateCompilation("[Instrumentation] " + declaration + " {}");
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new InstrumentationGenerator());

        // Act
        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics, TestContext.Current.CancellationToken);
        var generated = Assert.Single(driver.GetRunResult().GeneratedTrees).ToString();

        // Assert
        Assert.Empty(diagnostics);
        Assert.DoesNotContain(output.GetDiagnostics(TestContext.Current.CancellationToken), diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
        var type = output.GetTypeByMetadataName("Example");
        Assert.NotNull(type);
        Assert.Single(type.GetMembers("Meter"));
        Assert.Single(type.GetMembers("ActivitySource"));
        Assert.Equal(implementsContract, type.AllInterfaces.Any(contract => contract.Name == "IInstrumentation"));
        Assert.Contains("StartRootActivity", generated);
        var rootMethods = type.GetMembers("StartRootActivity").OfType<IMethodSymbol>().ToList();
        Assert.Equal(4, rootMethods.Count);
        Assert.All(rootMethods, method => Assert.Equal("linkType", method.Parameters[^1].Name));
    }

    private static CSharpCompilation CreateCompilation(string declaration)
    {
        var platformAssemblies = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);
        var references = platformAssemblies.Select(path => MetadataReference.CreateFromFile(path)).ToList();
        references.Add(MetadataReference.CreateFromFile(typeof(InstrumentationAttribute).Assembly.Location));
        return CSharpCompilation.Create("GeneratorTests",
            [CSharpSyntaxTree.ParseText("using SecureHive.Diagnostics.Abstractions.Attributes; " + declaration)],
            references, new(OutputKind.DynamicallyLinkedLibrary));
    }
}
