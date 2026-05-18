var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("projectdb");

var api = builder
    .AddProject<Projects.Project_Api>("api")
    .WithReference(postgres)
    .WaitFor(postgres);

builder
    .AddProject<Projects.Project_Worker>("worker")
    .WithReference(postgres)
    .WaitFor(postgres);

builder
    .AddJavaScriptApp("web", "../../frontend/web", "dev")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

builder.Build().Run();
