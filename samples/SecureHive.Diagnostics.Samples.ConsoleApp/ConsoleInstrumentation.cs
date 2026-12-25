using System.Diagnostics.Metrics;
using SecureHive.Diagnostics.Abstractions.Attributes;

namespace SecureHive.Diagnostics.Samples.ConsoleApp;

[Instrumentation]
public static partial class ConsoleInstrumentation
{
    public static readonly Counter<long> Operations;

    static ConsoleInstrumentation()
    {
        Operations = Meter.CreateCounter<long>("sample.operations");
    }
}
