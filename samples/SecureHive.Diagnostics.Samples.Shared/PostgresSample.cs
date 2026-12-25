using Microsoft.EntityFrameworkCore;

namespace SecureHive.Diagnostics.Samples.Shared;

public sealed class PostgresSample(PostgresSampleDbContext context) : IStorageSample
{
    public async Task<Guid> InsertAsync(CancellationToken cancellationToken)
    {
        using var activity = StorageInstrumentation.StartActivity<PostgresSample>();
        var item = new SampleDatabaseItem { Id = Guid.NewGuid(), Value = "Postgres sample" };
        context.Items.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item.Id;
    }

    public async Task<string?> ReadAsync(Guid id, CancellationToken cancellationToken)
    {
        using var activity = StorageInstrumentation.StartActivity<PostgresSample>();
        return await context.Items.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => item.Value)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        using var activity = StorageInstrumentation.StartActivity<PostgresSample>();
        return await context.Items.Where(item => item.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }
}
