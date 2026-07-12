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
        await using var container = await _fixture.StartContainerAsync();

        // Then the container should start without errors
        var isRunning = await _fixture.WaitForContainerRunningAsync(container.Name, TimeSpan.FromSeconds(20));
        Assert.True(isRunning, "Expected the container to remain in the running state after start.");
    }

    [Example("Container is live after startup")]
    public async Task ContainerIsLiveAfterStartup()
    {
        // Given a container running the stub gateway is started
        await using var container = await _fixture.StartContainerAsync();

        // When the operator inspects the container health state
        using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        var responseBody = await httpClient.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // Then the container is reported as live
        Assert.Equal("healthy", responseBody);
    }
}
