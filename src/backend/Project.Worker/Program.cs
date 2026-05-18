using Project.Composition;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddProjectBackend(builder.Configuration);

var host = builder.Build();

await host.RunAsync();
