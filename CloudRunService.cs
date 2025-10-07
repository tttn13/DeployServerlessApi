using Google.Cloud.Run.V2;
using Google.Api.Gax.ResourceNames;
using Google.LongRunning;
using DotNetEnv;
using Google.Cloud.Iam.V1;
using Task = System.Threading.Tasks.Task;

public class CloudRunService
{
    private readonly ServicesClient _servicesClient;

    public CloudRunService()
    {
        _servicesClient = ServicesClient.Create();
    }

    public async Task<string> DeployServiceAsync(DeploymentConfigs config)
    {
        try
        {
            ServiceName serviceName = new ServiceName(config.ProjectId, config.Region, config.ServiceName);

            Service? existingService = null;

            try
            {
                existingService = await _servicesClient.GetServiceAsync(serviceName);
            }
            catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
            {
                // Service doesn't exist yet, will create it
            }


            var revisionTemplate = ConfigureContainerAndVolumeAsync(config);

            Operation<Service, Service> operation;


            if (existingService == null)
            {
                LocationName locationName = new LocationName(config.ProjectId, config.Region);

                Service newService = new Service
                {
                    Template = revisionTemplate,
                    Ingress = IngressTraffic.All,

                };

                operation = await _servicesClient.CreateServiceAsync(
                    parent: locationName.ToString(),
                    service: newService,
                    serviceId: config.ServiceName);
            }
            else
            {
                Service updateService = new Service
                {
                    ServiceName = serviceName,
                    Template = revisionTemplate,
                    Ingress = IngressTraffic.All,
                };

                operation = await _servicesClient.UpdateServiceAsync(updateService);
            }

            var completedService = await operation.PollUntilCompletedAsync();
            var result = completedService.Result;

            Console.Error.WriteLine($"Deployment completed successfully");
            await SetPublicAccessAsync(config);

            return result.Uri;
        }
        catch (Exception ex)
        {
            return $"L Deployment failed: {ex.Message}\n{ex.StackTrace}";
        }
    }

    private RevisionTemplate ConfigureContainerAndVolumeAsync(DeploymentConfigs config)
    {
        var container = new Container
        {
            Image = config.ImagePath,
        };

        if (!string.IsNullOrWhiteSpace(config.EnvFilePath))
        {
            var envVars = LoadEnvironmentVariablesFromEnvFile(config.EnvFilePath);
            foreach (var (key, value) in envVars)
            {
                container.Env.Add(new EnvVar { Name = key, Value = value });
            }
        }

        var revisionTemplate = new RevisionTemplate
        {
            Containers = { container }
        };

        return revisionTemplate;
    }

    private Dictionary<string, string> LoadEnvironmentVariablesFromEnvFile(string envFilePath)
    {
        var envVars = Env.Load(envFilePath);
        return new Dictionary<string, string>(envVars);
    }


    private async Task SetPublicAccessAsync(DeploymentConfigs config)
    {
        try
        {
            var serviceResourceName = ServiceName.FromProjectLocationService(config.ProjectId, config.Region, config.ServiceName);

            Policy policy = await _servicesClient.GetIamPolicyAsync(new GetIamPolicyRequest
            {
                Resource = serviceResourceName.ToString()
            });


            policy.Bindings.Add(new Binding
            {
                Role = "roles/run.invoker",
                Members = { "allUsers" }
            });

            await _servicesClient.SetIamPolicyAsync(new SetIamPolicyRequest
            {
                Resource = serviceResourceName.ToString(),
                Policy = policy
            });

        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error setting public access: {ex.Message}");
            throw;
        }
    }

}



