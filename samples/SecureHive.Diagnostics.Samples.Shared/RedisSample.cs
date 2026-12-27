namespace SecureHive.Diagnostics.Samples.Shared;

public sealed class RedisSample(CacheConnections connections) : IStorageSample
{
    public async Task<Guid> InsertAsync(CancellationToken cancellationToken)
    {
        using var activity = StorageInstrumentation.StartActivity<RedisSample>();
        var connection = await connections.GetAsync("redis", cancellationToken);
        var id = Guid.NewGuid();
        // Expire abandoned samples if the host stops before deletion.
        await connection.GetDatabase().StringSetAsync($"diagnostics:sample:{id:D}", "Redis sample",
            TimeSpan.FromMinutes(5)).WaitAsync(cancellationToken);
        return id;
    }

    public async Task<string?> ReadAsync(Guid id, CancellationToken cancellationToken)
    {
        using var activity = StorageInstrumentation.StartActivity<RedisSample>();
        var connection = await connections.GetAsync("redis", cancellationToken);
        var value = await connection.GetDatabase().StringGetAsync($"diagnostics:sample:{id:D}")
            .WaitAsync(cancellationToken);
        return value.IsNull ? null : value.ToString();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        using var activity = StorageInstrumentation.StartActivity<RedisSample>();
        var connection = await connections.GetAsync("redis", cancellationToken);
        return await connection.GetDatabase().KeyDeleteAsync($"diagnostics:sample:{id:D}")
            .WaitAsync(cancellationToken);
    }
}
