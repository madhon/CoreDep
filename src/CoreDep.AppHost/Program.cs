var builder = DistributedApplication.CreateBuilder(args);

var app = builder.AddDotnetProject("app2", "../CoreDep/CoreDep.csproj");

await builder.Build().RunAsync().ConfigureAwait(false);