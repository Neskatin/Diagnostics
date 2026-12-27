using System.Text.Json.Serialization;

namespace SecureHive.Diagnostics.Samples.AotApp;

[JsonSerializable(typeof(Dictionary<string, string>))]
[JsonSerializable(typeof(List<Guid>))]
internal sealed partial class AotJsonContext : JsonSerializerContext;
