namespace SecureHive.Diagnostics.Abstractions.Attributes;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
public sealed class TagAttribute : Attribute
{
    public TagAttribute() : this(typeof(string)) { }

    public TagAttribute(Type valueType) => ValueType = valueType;

    public Type ValueType { get; }
}

