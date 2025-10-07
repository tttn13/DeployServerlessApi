using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure all logs to go to stderr
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

builder.Services.AddScoped<CloudRunService>();

await builder.Build().RunAsync();

[McpServerToolType]
public static class DeployTool
{
    [McpServerTool(Name = "DeployViaDockerImage"), Description("Deploy the API as Serverless Function")]
    public static async Task<string> Deploy(
    CloudRunService cloudService,
    DeploymentConfigs deployConfigs)
    {
        var result = await cloudService.DeployServiceAsync(deployConfigs);
        return result;
    }
}

public class DeploymentConfigs
{
    [Description("Google Cloud Project ID")]
    public string ProjectId { get; set; } = "";

    [Description("Name of the Cloud Run service")]
    public string ServiceName { get; set; } = "";

    [Description("Deployment region (e.g., us-central1)")]
    public string Region { get; set; } = "";

    [Description("Container image path (e.g., gcr.io/project/image:tag)")]
    public string ImagePath { get; set; } = "";

    [Description("Optional path to .env file for environment variables")]
    public string? EnvFilePath { get; set; }
}