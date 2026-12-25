using Microsoft.EntityFrameworkCore;

namespace SecureHive.Diagnostics.Samples.Shared;

public sealed class SqliteSample(SqliteSampleDbContext context) : IStorageSample
{
    public async Task<Guid> InsertAsync(CancellationToken cancellationToken)
    {
        using var activity = StorageInstrumentation.StartActivity<SqliteSample>();
        var item = new SampleDatabaseItem { Id = Guid.NewGuid(), Value = "Sqlite sample" };
        context.Items.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        return item.Id;
    }

    public async Task<string?> ReadAsync(Guid id, CancellationToken cancellationToken)
    {
        using var activity = StorageInstrumentation.StartActivity<SqliteSample>();
        return await context.Items.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => item.Value)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        using var activity = StorageInstrumentation.StartActivity<SqliteSample>();
        return await context.Items.Where(item => item.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }
}
