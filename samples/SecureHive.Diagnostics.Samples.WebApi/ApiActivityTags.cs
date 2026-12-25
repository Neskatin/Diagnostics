using SecureHive.Diagnostics.Abstractions.Attributes;
namespace SecureHive.Diagnostics.Samples.WebApi;

[ActivityExtensions]
public static partial class ApiActivityTags
{
    [Tag(typeof(int))]
    public const string ApiItemId = $"{ApiInstrumentation.AssemblyPrefix}.item.id";

    [Tag]
    public const string ApiOperation = $"{ApiInstrumentation.AssemblyPrefix}.operation";
    [Baggage]
    public const string ApiTenant = $"{ApiInstrumentation.AssemblyPrefix}.tenant";
}
