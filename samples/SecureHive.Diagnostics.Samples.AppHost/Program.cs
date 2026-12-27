using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

// MS SQL Server
var sqlPassword = builder.AddParameter(
    "sql-password",
    CreatePasswordDefault(),
    secret: true,
    persist: true
);
var sql = builder.AddSqlServer("sql", sqlPassword, port: 51743)
    .WithEndpointProxySupport(false)
    .WithImage("mssql/server:2025-CU6-ubuntu-24.04")
    .WithEnvironment("TZ", TimeZoneInfo.Local.Id)
    .WithDataVolume("sh-diagnostics-sql")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithContainerRuntimeArgs(
        "--label",
        "com.docker.compose.project=sh-diagnostics",
        "--label",
        "com.docker.compose.service=sql"
    );

var db = sql.AddDatabase("mssql", "SecureHive.Diagnostics");

// Postgres
var postgresPassword = builder.AddParameter(
    "postgres-password",
    CreatePasswordDefault(),
    secret: true,
    persist: true
);
var postgres = builder.AddPostgres("postgres", password: postgresPassword, port: 51432)
    .WithEndpointProxySupport(false)
    .WithEnvironment("TZ", TimeZoneInfo.Local.Id)
    .WithDataVolume("sh-diagnostics-postgres")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithContainerRuntimeArgs(
        "--label",
        "com.docker.compose.project=sh-diagnostics",
        "--label",
        "com.docker.compose.service=postgres"
    );

var postgresDb = postgres.AddDatabase("postgresdb", "SecureHive.Diagnostics");

// Redis
var redisPassword = builder.AddParameter(
    "redis-password",
    CreatePasswordDefault(),
    secret: true,
    persist: true
);
var redis = builder.AddRedis("redis", port: 51379)
    .WithEndpointProxySupport(false)
    .WithEnvironment("TZ", TimeZoneInfo.Local.Id)
    .WithDataVolume("sh-diagnostics-redis")
    .WithPassword(redisPassword)
    .WithPersistence()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithContainerRuntimeArgs(
        "--label",
        "com.docker.compose.project=sh-diagnostics",
        "--label",
        "com.docker.compose.service=redis"
    );

// Dragonfly
var dragonflyPassword = builder.AddParameter(
    "dragonfly-password",
    CreatePasswordDefault(),
    secret: true,
    persist: true
);
var dragonfly = builder.AddContainer("dragonfly-server", "dragonflydb/dragonfly", "v1.40.1")
    .WithImageRegistry("ghcr.io")
    .WithEndpoint(port: 51380, targetPort: 6379, name: "tcp", isProxied: false)
    .WithEnvironment("TZ", TimeZoneInfo.Local.Id)
    .WithEnvironment("DFLY_requirepass", dragonflyPassword)
    .WithVolume("sh-diagnostics-dragonfly", "/data")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithArgs("--proactor_threads=1", "--maxmemory=512mb", "--dir=/data", "--snapshot_cron=*/5 * * * *")
    .WithContainerRuntimeArgs(
        "--label",
        "com.docker.compose.project=sh-diagnostics",
        "--label",
        "com.docker.compose.service=dragonfly"
    );
var dragonflyEndpoint = dragonfly.GetEndpoint("tcp");
var dragonflyConnection = builder.AddConnectionString(
    "dragonfly",
    ReferenceExpression.Create(
        $"{dragonflyEndpoint.Property(EndpointProperty.Host)}:{dragonflyEndpoint.Property(EndpointProperty.Port)},password={dragonflyPassword}"
    )
);

// Schema deployment completes once before any of the sample hosts start.
var sqliteConnectionString = builder.Configuration.GetConnectionString("sqlite")
    ?? $"Data Source={Path.Combine(builder.AppHostDirectory, "diagnostics-samples.db")}";
var sqlite = builder.AddConnectionString("sqlite", ReferenceExpression.Create($"{sqliteConnectionString}"));
var migrations = builder.AddProject<Projects.SecureHive_Diagnostics_Samples_ConsoleApp>("database-migrations")
    .WithEnvironment("OTEL_SEMCONV_STABILITY_OPT_IN", "database/dup")
    .WithArgs("--migrate-databases")
    .WithReference(db).WaitFor(db)
    .WithReference(postgresDb).WaitFor(postgresDb)
    .WithReference(sqlite);

// Projects
builder.AddProject<Projects.SecureHive_Diagnostics_Samples_WebApi>("webapi")
    .WithEnvironment("OTEL_SEMCONV_STABILITY_OPT_IN", "database/dup")
    .WithReference(sqlite)
    .WaitForCompletion(migrations)
    .WithReference(db).WaitFor(db)
    .WithReference(postgresDb).WaitFor(postgresDb)
    .WithReference(redis).WaitFor(redis)
    .WithReference(dragonflyConnection).WaitFor(dragonfly);

builder.AddProject<Projects.SecureHive_Diagnostics_Samples_WorkerService>("worker")
    .WithEnvironment("OTEL_SEMCONV_STABILITY_OPT_IN", "database/dup")
    .WithReference(sqlite)
    .WaitForCompletion(migrations)
    .WithReference(db).WaitFor(db)
    .WithReference(postgresDb).WaitFor(postgresDb)
    .WithReference(redis).WaitFor(redis)
    .WithReference(dragonflyConnection).WaitFor(dragonfly);

builder.AddProject<Projects.SecureHive_Diagnostics_Samples_ConsoleApp>("console")
    .WithEnvironment("OTEL_SEMCONV_STABILITY_OPT_IN", "database/dup")
    .WithReference(sqlite)
    .WaitForCompletion(migrations)
    .WithReference(db).WaitFor(db)
    .WithReference(postgresDb).WaitFor(postgresDb)
    .WithReference(redis).WaitFor(redis)
    .WithReference(dragonflyConnection).WaitFor(dragonfly);

builder.Build().Run();

// Generated on first run and persisted in user secrets. Special characters are excluded to keep connection strings valid.
static GenerateParameterDefault CreatePasswordDefault() => new()
{
    MinLength = 22,
    MinLower = 1,
    MinUpper = 1,
    MinNumeric = 1,
    Special = false
};
