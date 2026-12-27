using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SecureHive.Diagnostics.Samples.ConsoleApp;
using SecureHive.Diagnostics.Samples.Shared;

var builder = Host.CreateApplicationBuilder(args);
builder.AddSampleDatabases();
builder.AddStorageSamples();
builder.Services.AddHostedService<StorageSampleService>();

builder.Services.AddHostedService<ConsoleSampleService>();
builder.Services.AddHostedService<TagsSampleService>();
builder.ConfigureOtlp(ConsoleInstrumentation.AssemblyName, TagsInstrumentation.AssemblyName, StorageInstrumentation.AssemblyName);

using var app = builder.Build();
if (args.Contains("--migrate-databases", StringComparer.Ordinal))
{
    await app.Services.MigrateSampleDatabasesAsync();

    return;
}

await app.RunAsync();
