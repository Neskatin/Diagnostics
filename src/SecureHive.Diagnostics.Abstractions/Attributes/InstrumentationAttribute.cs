namespace SecureHive.Diagnostics.Abstractions.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class InstrumentationAttribute : Attribute
{

    public InstrumentationAttribute() { }


    public InstrumentationAttribute(Type instrumentationType) => InstrumentationType = instrumentationType;


    public Type? InstrumentationType { get; }


    public string? AssemblyName { get; set; }


    public string? AssemblyPrefix { get; set; }


    public string? AssemblyVersion { get; set; }
}
