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

    [Theory]
    [InlineData("[ActivityExtensions]", "JsonSerializer.Serialize(value))")]
    [InlineData("[ActivityExtensions(JsonSerializerContext = null)]", "JsonSerializer.Serialize(value))")]
    [InlineData(
        "[ActivityExtensions(JsonSerializerContext = typeof(TagJsonContext))]",
        "JsonSerializer.Serialize(value, typeof(global::System.Collections.Generic.Dictionary<string, string>), global::TagJsonContext.Default))"
    )]
    public void Generate_JsonTag_UsesConfiguredSerializer(string attribute, string expectedExpression)
    {
        // Arrange
        var compilation = CreateCompilation(attribute + """
             public static partial class Tags
            {
                [Tag(typeof(System.Collections.Generic.Dictionary<string, string>))] public const string Labels = "labels";
                [Tag(typeof(System.Collections.Generic.List<string>))] public const string Names = "names";
            }
            """ + JsonContextDeclaration);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new InstrumentationGenerator());

        // Act
        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics, TestContext.Current.CancellationToken);
        var generated = Assert.Single(driver.GetRunResult().GeneratedTrees).ToString();

        // Assert
        Assert.Empty(diagnostics);
        Assert.DoesNotContain(output.GetDiagnostics(TestContext.Current.CancellationToken), diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
        Assert.Contains(expectedExpression, generated);
        Assert.Contains("Enumerable.ToArray<string>(value)", generated);
    }

    [Theory]
    [InlineData("string")]
    [InlineData("int[]")]
    [InlineData("System.Text.Json.Serialization.JsonSerializerContext")]
    public void Generate_InvalidJsonSerializerContext_ReportsDiagnosticWithoutGeneratingSource(string contextType)
    {
        // Arrange
        var compilation = CreateCompilation(
            $"[ActivityExtensions(JsonSerializerContext = typeof({contextType}))] public static partial class Tags {{ [Tag] public const string Name = \"name\"; }}"
        );
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new InstrumentationGenerator());

        // Act
        var result = driver.RunGenerators(compilation, TestContext.Current.CancellationToken).GetRunResult();

        // Assert
        Assert.Equal("SHOTEL007", Assert.Single(result.Diagnostics).Id);
        Assert.Empty(result.GeneratedTrees);
    }

    // Stands in for the output of the System.Text.Json source generator, which does not run in these tests.
    private const string JsonContextDeclaration = """

        internal sealed class TagJsonContext : System.Text.Json.Serialization.JsonSerializerContext
        {
            public TagJsonContext() : base(null) { }
            public static TagJsonContext Default { get; } = new();
            protected override System.Text.Json.JsonSerializerOptions GeneratedSerializerOptions => null;
            public override System.Text.Json.Serialization.Metadata.JsonTypeInfo GetTypeInfo(System.Type type) => null;
        }
        """;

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
