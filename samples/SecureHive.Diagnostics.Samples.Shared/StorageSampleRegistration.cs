using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace SecureHive.Diagnostics.Samples.Shared;

public static class StorageSampleRegistration
{
    public static readonly IReadOnlyList<string> Stores = Array.AsReadOnly(
        new[] { "mssql", "postgresdb", "sqlite", "redis", "dragonfly" });

    public static void AddStorageSamples(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<CacheConnections>();
        builder.Services.AddKeyedScoped<IStorageSample, SqlServerSample>("mssql");
        builder.Services.AddKeyedScoped<IStorageSample, PostgresSample>("postgresdb");
        builder.Services.AddKeyedScoped<IStorageSample, SqliteSample>("sqlite");
        builder.Services.AddKeyedScoped<IStorageSample, RedisSample>("redis");
        builder.Services.AddKeyedScoped<IStorageSample, DragonflySample>("dragonfly");
    }
}
