using SecureHive.Diagnostics.Samples.Shared;

var builder = Host.CreateApplicationBuilder(args);
builder.AddSampleDatabases();
builder.AddStorageSamples();
builder.Services.AddHostedService<StorageSampleService>();
builder.ConfigureOtlp(StorageInstrumentation.AssemblyName);

using var app = builder.Build();
if (args.Contains("--migrate-databases", StringComparer.Ordinal))
{
    await app.Services.MigrateSampleDatabasesAsync();

    return;
}

await app.RunAsync();
