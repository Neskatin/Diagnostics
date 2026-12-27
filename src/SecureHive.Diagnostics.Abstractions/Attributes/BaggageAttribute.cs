namespace SecureHive.Diagnostics.Abstractions.Attributes;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
public sealed class BaggageAttribute : Attribute
{
    public BaggageAttribute() : this(typeof(string)) { }

    public BaggageAttribute(Type valueType) => ValueType = valueType;

    public Type ValueType { get; }
}

