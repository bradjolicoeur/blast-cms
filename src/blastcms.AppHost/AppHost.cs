var builder = DistributedApplication.CreateBuilder(args);

// Postgres server hosting both the blastcms application database and (self-provisioned
// by FusionAuth on first boot) the "fusionauth" database. Persisted with a data volume so
// state survives restarts, matching the named volume used by the old docker-compose stack.
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("blastcms-dbdata")
    .WithLifetime(ContainerLifetime.Persistent);

var blastcmsDb = postgres.AddDatabase("blastcms-database", "blastcms_database");

// FusionAuth has no typed Aspire integration, so it's modeled as a raw container.
// It reuses the Postgres server's admin credentials to self-provision its own
// "fusionauth" database/user on first boot (same pattern as docker-compose.yml).
var fusionauth = builder.AddContainer("fusionauth", "fusionauth/fusionauth-app", "latest")
    .WithBindMount("../../kickstart", "/usr/local/fusionauth/kickstart")
    .WithVolume("blastcms-fusionauth-config", "/usr/local/fusionauth/config")
    .WithEnvironment("DATABASE_URL", ReferenceExpression.Create($"jdbc:postgresql://{postgres.Resource.Host}:{postgres.Resource.Port}/fusionauth"))
    .WithEnvironment("DATABASE_ROOT_USERNAME", postgres.Resource.UserNameReference)
    .WithEnvironment("DATABASE_ROOT_PASSWORD", postgres.Resource.PasswordParameter)
    .WithEnvironment("DATABASE_USERNAME", "fusionauth")
    .WithEnvironment("DATABASE_PASSWORD", "hkaLBM3RVnyYeYeqE3WI1w2e4Avpy0Wd5O3s3")
    .WithEnvironment("FUSIONAUTH_APP_MEMORY", "512M")
    .WithEnvironment("FUSIONAUTH_APP_RUNTIME_MODE", "development")
    .WithEnvironment("FUSIONAUTH_APP_URL", "http://localhost:9011")
    .WithEnvironment("SEARCH_TYPE", "database")
    .WithEnvironment("FUSIONAUTH_APP_KICKSTART_FILE", "/usr/local/fusionauth/kickstart/kickstart.json")
    // Fixed port: blastcms.web's OIDC authority/redirect URLs are hardcoded to
    // http://localhost:9011, so this endpoint cannot be dynamically assigned.
    .WithEndpoint(port: 9011, targetPort: 9011, name: "http", scheme: "http")
    .WaitFor(postgres);

var blastcmsWeb = builder.AddProject<Projects.blastcms_web>("blastcms-web")
    .WithEnvironment("BLASTCMS_DB", blastcmsDb.Resource.ConnectionStringExpression)
    .WithEnvironment("OIDCAuthority", "http://localhost:9011")
    .WithEnvironment("FusionAuthApiUrl", "http://localhost:9011")
    .WaitFor(blastcmsDb)
    .WaitFor(fusionauth);

builder.AddProject<Projects.blastcms_McpServer>("blastcms-mcp")
    .WithEnvironment("BLAST_CMS_BASE_URL", blastcmsWeb.GetEndpoint("http"))
    .WaitFor(blastcmsWeb);

builder.Build().Run();
