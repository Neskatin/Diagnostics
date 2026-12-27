using SecureHive.Diagnostics.Abstractions.Attributes;
namespace SecureHive.Diagnostics.Samples.ConsoleApp;

[ActivityExtensions]
public static partial class ConsoleActivityTags
{
    [Tag]
    public const string ConsoleOperation = $"{ConsoleInstrumentation.AssemblyPrefix}.operation";
    [Baggage]
    public const string ConsoleTenant = $"{ConsoleInstrumentation.AssemblyPrefix}.tenant";
}
