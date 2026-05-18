using Project.Composition;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

_ = builder.Services.AddProjectBackend(builder.Configuration);

IHost host = builder.Build();

await host.RunAsync().ConfigureAwait(false);
