using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace SecureHive.Diagnostics.Generators;

public sealed partial class InstrumentationGenerator
{
    private const string InstrumentationAttributeMetadataName =
        "SecureHive.Diagnostics.Abstractions.Attributes.InstrumentationAttribute";

    private static readonly DiagnosticDescriptor _typeMustBePartial = new(
        "SHOTEL001",
        "Instrumentation type must be partial",
        "Type '{0}' must be partial to generate instrumentation members",
        "SecureHive.Diagnostics",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true
    );

    private static readonly DiagnosticDescriptor _typeMustBeTopLevel = new(
        "SHOTEL003",
        "Instrumentation type must be top-level",
        "Type '{0}' must be declared directly in a namespace",
        "SecureHive.Diagnostics",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true
    );

    private static void RegisterInstrumentation(IncrementalGeneratorInitializationContext context)
    {
        var candidates = context.SyntaxProvider.ForAttributeWithMetadataName(
            InstrumentationAttributeMetadataName,
            static (node, _) => node is ClassDeclarationSyntax,
            static (generatorContext, _) => CreateInstrumentationModel(generatorContext)
        );

        context.RegisterSourceOutput(
            candidates, static (productionContext, model) =>
            {
                foreach (var diagnostic in model.Diagnostics)
                    productionContext.ReportDiagnostic(diagnostic);

                if (model.Diagnostics.Length == 0)
                    productionContext.AddSource(
                        model.HintName, SourceText.From(RenderInstrumentation(model), Encoding.UTF8)
                    );
            }
        );
    }

    private static InstrumentationModel CreateInstrumentationModel(GeneratorAttributeSyntaxContext context)
    {
        var type = (INamedTypeSymbol)context.TargetSymbol;
        var syntax = (ClassDeclarationSyntax)context.TargetNode;
        var diagnostics = ImmutableArray.CreateBuilder<Diagnostic>();
        var location = syntax.Identifier.GetLocation();

        if (!syntax.Modifiers.Any(SyntaxKind.PartialKeyword))
            diagnostics.Add(Diagnostic.Create(_typeMustBePartial, location, type.Name));

        if (type.ContainingType is not null || type.Arity != 0)
            diagnostics.Add(Diagnostic.Create(_typeMustBeTopLevel, location, type.Name));

        var attribute = context.Attributes[0];
        var sharedType = attribute.ConstructorArguments.Length == 1
            ? attribute.ConstructorArguments[0].Value as INamedTypeSymbol
            : null;
        var sharedTypeName = sharedType?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        var assemblyNamespace = type.ContainingNamespace.IsGlobalNamespace
            ? type.ContainingAssembly.Name
            : type.ContainingNamespace.ToDisplayString();

        var assemblyName = GetNamedString(attribute, nameof(InstrumentationModel.AssemblyName)) ?? assemblyNamespace;
        var assemblyPrefix = GetNamedString(attribute, nameof(InstrumentationModel.AssemblyPrefix)) ??
                             ToPrefix(assemblyNamespace);
        var assemblyVersion = GetNamedString(attribute, nameof(InstrumentationModel.AssemblyVersion))
                              ?? type.ContainingAssembly.Identity.Version.ToString();

        return new InstrumentationModel(
            type.ContainingNamespace.IsGlobalNamespace ? null : type.ContainingNamespace.ToDisplayString(),
            EscapeIdentifier(type.Name),
            GetAccessibility(type.DeclaredAccessibility),
            type.IsStatic,
            assemblyName,
            assemblyPrefix,
            assemblyVersion,
            sharedTypeName,
            type.GetMembers("AssemblyName").Length != 0,
            type.GetMembers("AssemblyPrefix").Length != 0,
            type.GetMembers("AssemblyVersion").Length != 0,
            type.GetMembers("Meter").Length != 0,
            type.GetMembers("ActivitySource").Length != 0,
            CreateHintName(type, "Instrumentation"),
            diagnostics.ToImmutable()
        );
    }

    private static string? GetNamedString(AttributeData attribute, string name)
    {
        foreach (var argument in attribute.NamedArguments)
        {
            if (argument.Key == name)
                return argument.Value.Value as string;
        }

        return null;
    }

    private static string ToPrefix(string value)
    {
        var result = new StringBuilder(value.Length + 8);

        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            if (char.IsUpper(character) && index > 0 && value[index - 1] != '.')
            {
                var previousIsLowerOrDigit = char.IsLower(value[index - 1]) || char.IsDigit(value[index - 1]);
                var nextIsLower = index + 1 < value.Length && char.IsLower(value[index + 1]);
                var startsWord = nextIsLower && (previousIsLowerOrDigit || char.IsUpper(value[index - 1]));

                if (startsWord)
                    result.Append('_');
            }

            result.Append(char.ToLower(character, CultureInfo.InvariantCulture));
        }

        return result.ToString();
    }

    private static string RenderInstrumentation(InstrumentationModel model)
    {
        var namespaceDeclaration = model.Namespace is null ? string.Empty : $"namespace {model.Namespace};\n\n";
        var assemblyName = SymbolDisplay.FormatLiteral(model.AssemblyName, quote: true);
        var assemblyPrefix = SymbolDisplay.FormatLiteral(model.AssemblyPrefix, quote: true);
        var assemblyVersion = SymbolDisplay.FormatLiteral(model.AssemblyVersion, quote: true);
        var staticModifier = model.IsStatic ? "static " : string.Empty;
        var instrumentationInterface = model.IsStatic
            ? string.Empty
            : " : global::SecureHive.Diagnostics.Abstractions.Contracts.IInstrumentation";
        var assemblyNameMember = model.HasAssemblyName
            ? string.Empty
            : $"public const string AssemblyName = {(model.SharedTypeName is null ? assemblyName : model.SharedTypeName + ".AssemblyName")};";
        var assemblyPrefixMember = model.HasAssemblyPrefix
            ? string.Empty
            : $"public const string AssemblyPrefix = {(model.SharedTypeName is null ? assemblyPrefix : model.SharedTypeName + ".AssemblyPrefix")};";
        var assemblyVersionMember = model.HasAssemblyVersion
            ? string.Empty
            : $"public static readonly string? AssemblyVersion = {(model.SharedTypeName is null
                ? assemblyVersion
                : model.SharedTypeName + ".AssemblyVersion")};";
        var meterMember = model.HasMeter
            ? string.Empty
            : $"public static readonly global::System.Diagnostics.Metrics.Meter Meter = {(model.SharedTypeName is null
                ? "new(AssemblyName, AssemblyVersion)"
                : model.SharedTypeName + ".Meter")};";
        var activitySourceMember = model.HasActivitySource
            ? string.Empty
            : $"public static readonly global::System.Diagnostics.ActivitySource ActivitySource = {(model.SharedTypeName is null
                    ? "new(AssemblyName, AssemblyVersion)"
                    : model.SharedTypeName + ".ActivitySource")};";
        var instanceProperties = model.IsStatic
            ? string.Empty
            : """
                  string global::SecureHive.Diagnostics.Abstractions.Contracts.IInstrumentation.AssemblyName => AssemblyName;

                  string global::SecureHive.Diagnostics.Abstractions.Contracts.IInstrumentation.AssemblyPrefix => AssemblyPrefix;

                  string? global::SecureHive.Diagnostics.Abstractions.Contracts.IInstrumentation.AssemblyVersion => AssemblyVersion;

                  global::System.Diagnostics.Metrics.Meter global::SecureHive.Diagnostics.Abstractions.Contracts.IInstrumentation.Meter => Meter;

                  global::System.Diagnostics.ActivitySource global::SecureHive.Diagnostics.Abstractions.Contracts.IInstrumentation.ActivitySource => ActivitySource;
              """;

        var members = new StringBuilder();
        foreach (var member in new[]
                 {
                     assemblyNameMember, assemblyPrefixMember,
                     assemblyVersionMember, meterMember,
                     activitySourceMember
                 })
        {
            if (member.Length != 0)
                members.Append("    ").Append(member).Append("\n\n");
        }

        if (instanceProperties.Length != 0)
            members.Append(instanceProperties).Append("\n\n");

        return $$"""
                 // <auto-generated />
                 #nullable enable
                 #pragma warning disable CS1591

                 {{namespaceDeclaration}}{{model.Accessibility}} {{staticModifier}}partial class {{model.TypeName}}{{instrumentationInterface}}
                 {
                 {{members}}    public {{staticModifier}}global::System.Diagnostics.Activity? StartActivity(
                         string name,
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         ActivitySource.StartActivity(name, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartActivity(
                         string typeName,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartActivity(ActivitySource, typeName, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartActivity<TCallerType>(
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartActivity<TCallerType>(ActivitySource, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartActivity(
                         global::System.Type callerType,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartActivity(ActivitySource, callerType, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? CreateActivity(
                         string name,
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         ActivitySource.CreateActivity(name, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? CreateActivity(
                         string typeName,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.CreateActivity(ActivitySource, typeName, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? CreateActivity<TCallerType>(
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.CreateActivity<TCallerType>(ActivitySource, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? CreateActivity(
                         global::System.Type callerType,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.CreateActivity(ActivitySource, callerType, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartRootActivity(
                         string typeName,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal,
                         global::SecureHive.Diagnostics.Abstractions.Contracts.ActivityLinkType linkType = global::SecureHive.Diagnostics.Abstractions.Contracts.ActivityLinkType.ContinuationOf) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartRootActivity(ActivitySource, typeName, callerMemberName, kind, linkType);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartRootActivity<TCallerType>(
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal,
                         global::SecureHive.Diagnostics.Abstractions.Contracts.ActivityLinkType linkType = global::SecureHive.Diagnostics.Abstractions.Contracts.ActivityLinkType.ContinuationOf) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartRootActivity<TCallerType>(ActivitySource, callerMemberName, kind, linkType);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartRootActivity(
                         global::System.Type callerType,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal,
                         global::SecureHive.Diagnostics.Abstractions.Contracts.ActivityLinkType linkType = global::SecureHive.Diagnostics.Abstractions.Contracts.ActivityLinkType.ContinuationOf) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartRootActivity(ActivitySource, callerType, callerMemberName, kind, linkType);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartRootActivity(
                         string name,
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal,
                         global::SecureHive.Diagnostics.Abstractions.Contracts.ActivityLinkType linkType = global::SecureHive.Diagnostics.Abstractions.Contracts.ActivityLinkType.ContinuationOf) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartRootActivity(ActivitySource, name, kind, linkType);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartIgnoredActivity(
                         string typeName,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartIgnoredActivity(ActivitySource, typeName, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartIgnoredActivity<TCallerType>(
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartIgnoredActivity<TCallerType>(ActivitySource, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartIgnoredActivity(
                         global::System.Type callerType,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartIgnoredActivity(ActivitySource, callerType, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartIgnoredActivity(
                         string name,
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartIgnoredActivity(ActivitySource, name, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartIgnoredRootActivity(
                         string typeName,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartIgnoredRootActivity(ActivitySource, typeName, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartIgnoredRootActivity<TCallerType>(
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartIgnoredRootActivity<TCallerType>(ActivitySource, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartIgnoredRootActivity(
                         global::System.Type callerType,
                         [global::System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "",
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartIgnoredRootActivity(ActivitySource, callerType, callerMemberName, kind);

                     public {{staticModifier}}global::System.Diagnostics.Activity? StartIgnoredRootActivity(
                         string name,
                         global::System.Diagnostics.ActivityKind kind = global::System.Diagnostics.ActivityKind.Internal) =>
                         global::SecureHive.Diagnostics.Abstractions.Extensions.ActivitySourceExtensions.StartIgnoredRootActivity(ActivitySource, name, kind);
                 }
                 """;
    }

    private sealed class InstrumentationModel
    {
        public InstrumentationModel(
            string? @namespace,
            string typeName,
            string accessibility,
            bool isStatic,
            string assemblyName,
            string assemblyPrefix,
            string assemblyVersion,
            string? sharedTypeName,
            bool hasAssemblyName,
            bool hasAssemblyPrefix,
            bool hasAssemblyVersion,
            bool hasMeter,
            bool hasActivitySource,
            string hintName,
            ImmutableArray<Diagnostic> diagnostics
        )
        {
            Namespace = @namespace;
            TypeName = typeName;
            Accessibility = accessibility;
            IsStatic = isStatic;
            AssemblyName = assemblyName;
            AssemblyPrefix = assemblyPrefix;
            AssemblyVersion = assemblyVersion;
            SharedTypeName = sharedTypeName;
            HasAssemblyName = hasAssemblyName;
            HasAssemblyPrefix = hasAssemblyPrefix;
            HasAssemblyVersion = hasAssemblyVersion;
            HasMeter = hasMeter;
            HasActivitySource = hasActivitySource;
            HintName = hintName;
            Diagnostics = diagnostics;
        }

        public string? Namespace { get; }
        public string TypeName { get; }
        public string Accessibility { get; }
        public bool IsStatic { get; }
        public string AssemblyName { get; }
        public string AssemblyPrefix { get; }
        public string AssemblyVersion { get; }
        public string? SharedTypeName { get; }
        public bool HasAssemblyName { get; }
        public bool HasAssemblyPrefix { get; }
        public bool HasAssemblyVersion { get; }
        public bool HasMeter { get; }
        public bool HasActivitySource { get; }
        public string HintName { get; }
        public ImmutableArray<Diagnostic> Diagnostics { get; }
    }
}
