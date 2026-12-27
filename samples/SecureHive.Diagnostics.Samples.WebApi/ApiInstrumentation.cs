using System.Diagnostics;
using System.Diagnostics.Metrics;
using SecureHive.Diagnostics.Abstractions.Attributes;

namespace SecureHive.Diagnostics.Samples.WebApi;

[Instrumentation]
public static partial class ApiInstrumentation
{
    public static readonly Counter<long> Operations;

    static ApiInstrumentation()
    {
        Operations = Meter.CreateCounter<long>("sample.operations");
    }
}

[Instrumentation]
public partial class ApiDiInstrumentation
{
    public const string AssemblyName = ApiInstrumentation.AssemblyName;
    public const string AssemblyPrefix = ApiInstrumentation.AssemblyPrefix;
    public static readonly string? AssemblyVersion = ApiInstrumentation.AssemblyVersion;
    public static readonly ActivitySource ActivitySource = ApiInstrumentation.ActivitySource;
    public static readonly Meter Meter = ApiInstrumentation.Meter;
}


[Instrumentation(typeof(ApiInstrumentation))]
public partial class ApiDi2Instrumentation;
