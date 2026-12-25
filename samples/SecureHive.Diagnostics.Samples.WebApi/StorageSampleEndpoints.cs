using SecureHive.Diagnostics.Samples.Shared;

namespace SecureHive.Diagnostics.Samples.WebApi;

internal static class StorageSampleEndpoints
{
    public static void MapStorageSamples(this WebApplication app)
    {
        foreach (var store in StorageSampleRegistration.Stores)
        {
            var group = app.MapGroup($"/samples/{store}");
            group.AddEndpointFilter(async (context, next) =>
            {
                if (store != "sqlite" && app.Configuration.GetConnectionString(store) is null)
                    return Results.Problem($"The {store} connection string is not configured.", statusCode: 503);

                return await next(context);
            });

            group.MapPost("/", async (IServiceProvider services, CancellationToken cancellationToken) =>
            {
                var sample = services.GetRequiredKeyedService<IStorageSample>(store);
                var id = await sample.InsertAsync(cancellationToken);
                return Results.Created($"/samples/{store}/{id:D}", new { Id = id });
            });

            group.MapGet("/{id:guid}", async (Guid id, IServiceProvider services, CancellationToken cancellationToken) =>
            {
                var sample = services.GetRequiredKeyedService<IStorageSample>(store);
                var value = await sample.ReadAsync(id, cancellationToken);
                return value is null ? Results.NotFound() : Results.Ok(new { Id = id, Value = value });
            });

            group.MapDelete("/{id:guid}", async (Guid id, IServiceProvider services, CancellationToken cancellationToken) =>
            {
                var sample = services.GetRequiredKeyedService<IStorageSample>(store);
                return await sample.DeleteAsync(id, cancellationToken) ? Results.NoContent() : Results.NotFound();
            });
        }
    }
}
