namespace SecureHive.Diagnostics.Abstractions.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class ActivityExtensionsAttribute : Attribute
{
    /// <summary>
    /// The source-generated <c>System.Text.Json.Serialization.JsonSerializerContext</c> used for tag values that are
    /// serialized as JSON. Required for those tags in trimmed or Native AOT applications; when null, reflection-based
    /// serialization is used.
    /// </summary>
    public Type? JsonSerializerContext { get; set; }
}
