// The coordinated build of the web client would otherwise leave reusable MSBuild nodes holding its output pipe open, so DCP never sees the build finish.
Environment.SetEnvironmentVariable("MSBUILDDISABLENODEREUSE", "1");

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("web", @"..\..\client\web\vc.Gamer.Client.Blazor\vc.Gamer.Client.Blazor.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();

/// <summary>Entry-point type exposed for the AppHost integration test.</summary>
public partial class Program;
