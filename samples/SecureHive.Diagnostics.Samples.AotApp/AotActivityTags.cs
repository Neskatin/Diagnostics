using SecureHive.Diagnostics.Abstractions.Attributes;

namespace SecureHive.Diagnostics.Samples.AotApp;

[ActivityExtensions(JsonSerializerContext = typeof(AotJsonContext))]
public static partial class AotActivityTags
{
    [Tag(typeof(Dictionary<string, string>))]
    public const string Labels = $"{AotInstrumentation.AssemblyPrefix}.labels";

    [Tag(typeof(List<Guid>))]
    public const string Ids = $"{AotInstrumentation.AssemblyPrefix}.ids";

    [Tag(typeof(List<string>))]
    public const string Names = $"{AotInstrumentation.AssemblyPrefix}.names";

    [Baggage(typeof(DayOfWeek))]
    public const string Day = $"{AotInstrumentation.AssemblyPrefix}.day";
}
