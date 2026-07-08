// Feature: Distribute the service as a container image
// Spec: specs/distribution.spec
namespace StubGateway.AcceptanceTests.Distribution;

[Feature("Distribute the service as a container image")]
[Rule("Service runs as a container image")]
public class ServiceRunsAsAContainerImage : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public ServiceRunsAsAContainerImage(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Container image can be started successfully")]
    public async Task ContainerImageCanBeStartedSuccessfully()
    {
        // Given a container image for the stub gateway is available
        // When the operator runs the image
        var container = await _fixture.StartContainerAsync();

        // Then the container should start without errors
        try
        {
            var isRunning = await _fixture.WaitForContainerRunningAsync(container.Name, TimeSpan.FromSeconds(20));
            Assert.True(isRunning, "Expected the container to remain in the running state after start.");
        }
        finally
        {
            await _fixture.RemoveContainerAsync(container.Name);
        }
    }

    [Example("Container image responds to health checks")]
    public async Task ContainerImageRespondsToHealthChecks()
    {
        // Given a container running the stub gateway is started
        var container = await _fixture.StartContainerAsync();

        try
        {
            // When a health check is performed
            using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            var (isHealthy, responseBody) = await _fixture.WaitForHealthResponseAsync(httpClient, container.HealthUri, TimeSpan.FromSeconds(30));

            // Then the container reports a healthy status
            Assert.True(isHealthy, $"Expected health endpoint at {container.HealthUri} to return 200 OK.");
            Assert.Equal("healthy", responseBody);
        }
        finally
        {
            await _fixture.RemoveContainerAsync(container.Name);
        }
    }
}
