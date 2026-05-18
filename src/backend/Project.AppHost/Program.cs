IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<PostgresDatabaseResource> postgres = builder
    .AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("projectdb");

IResourceBuilder<ProjectResource> api = builder
    .AddProject<Projects.Project_Api>("api")
    .WithReference(postgres)
    .WaitFor(postgres);

_ = builder
    .AddProject<Projects.Project_Worker>("worker")
    .WithReference(postgres)
    .WaitFor(postgres);

_ = builder
    .AddJavaScriptApp("web", "../../frontend/web", "dev")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

DistributedApplication app = builder.Build();
await app.RunAsync().ConfigureAwait(false);
