# Google Cloud Run MCP Server

A Model Context Protocol (MCP) server that enables deploying containerized applications to Google Cloud Run as serverless functions.

## Overview

This MCP server provides a tool for deploying Docker container images to Google Cloud Run, Google's fully managed serverless platform. It handles both new service creation and updates to existing services, including environment variable configuration and public access settings.

## Features

- **Automated Deployment**: Deploy Docker containers to Cloud Run with a single tool call
- **Service Management**: Automatically creates new services or updates existing ones
- **Environment Variables**: Load environment variables from `.env` files
- **Public Access**: Automatically configures public access (allUsers invoker permissions)
- **MCP Integration**: Seamlessly integrates with Claude and other MCP clients

## Prerequisites

- .NET 8.0 SDK or later
- Google Cloud Project with Cloud Run API enabled
- Google Cloud credentials configured (via `gcloud auth application-default login`)
- Docker container image pushed to a registry (e.g., Google Container Registry or Artifact Registry)

## Installation

1. Clone this repository
2. Restore dependencies:
   ```bash
   dotnet restore
   ```
3. Build the project:
   ```bash
   dotnet build
   ```

## Configuration

### MCP Client Setup

Add this server to your MCP client configuration (e.g., Claude Desktop):

```json
{
  "mcpServers": {
    "google-cloud-run": {
      "command": "dotnet",
      "args": ["run", "--project", "/path/to/ServerlessApi/ServerlessApi.csproj"]
    }
  }
}
```

### Google Cloud Authentication

Ensure you have authenticated with Google Cloud:

```bash
gcloud auth application-default login
```

## Available Tools

### DeployViaDockerImage

Deploys an API as a serverless function on Google Cloud Run.

**Parameters:**

- `projectId` (required): Google Cloud Project ID
- `serviceName` (required): Name of the Cloud Run service
- `region` (required): Deployment region (e.g., `us-central1`, `europe-west1`)
- `imagePath` (required): Container image path (e.g., `gcr.io/my-project/my-app:tag` or `us-docker.pkg.dev/my-project/my-repo/my-app:tag`)
- `envFilePath` (optional): Path to `.env` file for environment variables

**Example Usage:**

```
Deploy my API using the DeployViaDockerImage tool with:
- projectId: my-gcp-project
- serviceName: my-api-service
- region: us-central1
- imagePath: gcr.io/my-gcp-project/my-api:latest
- envFilePath: /path/to/.env
```

**Returns:**

The public URL of the deployed Cloud Run service.

## How It Works

1. **Service Detection**: Checks if a Cloud Run service with the given name already exists
2. **Configuration**: Configures container image and environment variables from `.env` file (if provided)
3. **Deployment**: Creates a new service or updates an existing one
4. **Public Access**: Sets IAM policy to allow public access (`allUsers` as `roles/run.invoker`)
5. **URL Return**: Returns the public URL of the deployed service

## Dependencies

- **ModelContextProtocol** (v0.4.0-preview.1): MCP server framework
- **Google.Cloud.Run.V2** (v2.16.0): Google Cloud Run API client
- **DotNetEnv** (v3.1.1): Environment variable file parser
- **Microsoft.Extensions.Hosting** (v9.0.9): Application hosting framework

## Development

Run the server locally:

```bash
dotnet run
```

The server uses stdio transport, communicating via standard input/output streams as required by the MCP protocol.

## Security Considerations

- This server automatically grants public access (`allUsers`) to deployed services
- Ensure your container images don't contain sensitive information
- Use environment variables for secrets rather than hardcoding them
- Consider using Google Cloud Secret Manager for sensitive data

## License

[Add your license here]

## Contributing

[Add contribution guidelines here]
