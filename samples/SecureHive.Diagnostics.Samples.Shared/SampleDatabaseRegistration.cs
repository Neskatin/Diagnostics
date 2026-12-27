using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace SecureHive.Diagnostics.Samples.Shared;

public static class SampleDatabaseRegistration
{
    public static void AddSampleDatabases(this IHostApplicationBuilder builder)
    {
        SQLitePCL.Batteries_V2.Init();
        builder.Services.AddDbContext<SqlServerSampleDbContext>((services, options) =>
            options.UseSqlServer(ConnectionString(services, "mssql"), provider => provider.CommandTimeout(10)));
        builder.Services.AddDbContext<PostgresSampleDbContext>((services, options) =>
            options.UseNpgsql(ConnectionString(services, "postgresdb"), provider => provider.CommandTimeout(10)));
        builder.Services.AddDbContext<SqliteSampleDbContext>((services, options) =>
            options.UseSqlite(services.GetRequiredService<IConfiguration>().GetConnectionString("sqlite")
                ?? "Data Source=diagnostics-samples.db", provider => provider.CommandTimeout(10)));

        builder.Services.AddKeyedScoped<SampleDbContext>("mssql",
            (services, _) => services.GetRequiredService<SqlServerSampleDbContext>());
        builder.Services.AddKeyedScoped<SampleDbContext>("postgresdb",
            (services, _) => services.GetRequiredService<PostgresSampleDbContext>());
        builder.Services.AddKeyedScoped<SampleDbContext>("sqlite",
            (services, _) => services.GetRequiredService<SqliteSampleDbContext>());
    }

    private static string ConnectionString(IServiceProvider services, string store) =>
        services.GetRequiredService<IConfiguration>().GetConnectionString(store)
        ?? throw new InvalidOperationException($"Configure ConnectionStrings__{store} or run the Aspire AppHost.");
}

/// <summary>Explicit schema deployment for the sample databases. Run before starting application traffic.</summary>
public static class SampleDatabaseMigrations
{
    public static async Task WriteHeartbeatAsync(
        this IServiceProvider services, string source, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        foreach (var store in new[] { "mssql", "postgresdb", "sqlite" })
        {
            if (store != "sqlite" && configuration.GetConnectionString(store) is null)
                continue;

            var context = scope.ServiceProvider.GetRequiredKeyedService<SampleDbContext>(store);
            context.Items.Add(new SampleDatabaseItem { Id = Guid.NewGuid(), Value = source });
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    public static async Task MigrateSampleDatabasesAsync(
        this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        foreach (var store in new[] { "mssql", "postgresdb", "sqlite" })
        {
            if (store != "sqlite" && configuration.GetConnectionString(store) is null)
                continue;

            var context = scope.ServiceProvider.GetRequiredKeyedService<SampleDbContext>(store);
            await context.Database.MigrateAsync(cancellationToken);
        }
    }
}
