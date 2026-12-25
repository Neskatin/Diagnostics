using System.Collections.Concurrent;
using Microsoft.Extensions.Configuration;
using OpenTelemetry.Instrumentation.StackExchangeRedis;
using StackExchange.Redis;

namespace SecureHive.Diagnostics.Samples.Shared;

// Multiplexers are expensive: share one per server for the lifetime of each sample host.
public sealed class CacheConnections(IConfiguration configuration) : IAsyncDisposable
{
    private readonly ConcurrentDictionary<string, Lazy<Task<ConnectionMultiplexer>>> _connections = new();
    private readonly Lock _instrumentationLock = new();
    private readonly List<ConnectionMultiplexer> _instrumentedConnections = [];
    private StackExchangeRedisInstrumentation? _instrumentation;

    internal void ConfigureInstrumentation(StackExchangeRedisInstrumentation instrumentation)
    {
        lock (_instrumentationLock)
        {
            _instrumentation = instrumentation;
            foreach (var connection in _instrumentedConnections)
                instrumentation.AddConnection(connection);
        }
    }

    public Task<ConnectionMultiplexer> GetAsync(string store, CancellationToken cancellationToken) =>
        _connections.GetOrAdd(store, name => new(() => ConnectAsync(name))).Value.WaitAsync(cancellationToken);

    private async Task<ConnectionMultiplexer> ConnectAsync(string store)
    {
        var connectionString = configuration.GetConnectionString(store)
            ?? throw new InvalidOperationException($"Configure ConnectionStrings__{store} or run the Aspire AppHost.");
        var options = ConfigurationOptions.Parse(connectionString);
        options.AbortOnConnectFail = false;
        options.ConnectTimeout = 5000;
        options.AsyncTimeout = 5000;
        var connection = await ConnectionMultiplexer.ConnectAsync(options);
        lock (_instrumentationLock)
        {
            _instrumentedConnections.Add(connection);
            _instrumentation?.AddConnection(connection);
        }

        return connection;
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var lazy in _connections.Values.Where(value => value.IsValueCreated))
        {
            if (lazy.Value.IsFaulted || lazy.Value.IsCanceled)
                continue;
            var connection = await lazy.Value;
            await connection.CloseAsync();
            connection.Dispose();
        }
    }
}
