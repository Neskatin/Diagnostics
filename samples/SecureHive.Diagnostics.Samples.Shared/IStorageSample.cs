namespace SecureHive.Diagnostics.Samples.Shared;

public interface IStorageSample
{
    Task<Guid> InsertAsync(CancellationToken cancellationToken);
    Task<string?> ReadAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
