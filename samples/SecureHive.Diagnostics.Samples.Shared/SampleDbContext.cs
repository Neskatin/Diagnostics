using Microsoft.EntityFrameworkCore;

namespace SecureHive.Diagnostics.Samples.Shared;

public abstract class SampleDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<SampleDatabaseItem> Items => Set<SampleDatabaseItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var item = modelBuilder.Entity<SampleDatabaseItem>();
        item.ToTable("diagnostics_sample");
        item.HasKey(entity => entity.Id);
        item.Property(entity => entity.Id).HasColumnName("id").ValueGeneratedNever();
        item.Property(entity => entity.Value).HasColumnName("value").HasMaxLength(100).IsRequired();
    }
}

public sealed class SqlServerSampleDbContext(DbContextOptions<SqlServerSampleDbContext> options)
    : SampleDbContext(options);

public sealed class PostgresSampleDbContext(DbContextOptions<PostgresSampleDbContext> options)
    : SampleDbContext(options);

public sealed class SqliteSampleDbContext(DbContextOptions<SqliteSampleDbContext> options)
    : SampleDbContext(options);

public sealed class SampleDatabaseItem
{
    public Guid Id { get; set; }
    public string Value { get; set; } = "";
}
