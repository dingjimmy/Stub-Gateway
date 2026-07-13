// Feature: Run the stub service for acceptance tests
// Spec: specs/run-stub-service.spec
using System.Text.Json;

namespace StubGateway.AcceptanceTests.RunStubService;

[Feature("Run the stub service for acceptance tests")]
[Rule("The service exposes a reachable HTTP endpoint for tests")]
[Collection("RunStubService")]
public class TheServiceExposesAReachableHttpEndpointForTests : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public TheServiceExposesAReachableHttpEndpointForTests(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Start listening on a chosen port")]
    public async Task StartListeningOnAChosenPort()
    {
        // Given no stub service is listening on port 9090
        using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        var healthUri = new Uri("http://127.0.0.1:9090/health");
        var wasReachableBeforeStart = await httpClient.IsReachableAsync(healthUri);
        Assert.False(wasReachableBeforeStart, "Expected no service to be reachable on port 9090 before starting the stub service.");

        // When the operator starts the stub service on port 9090
        await using var container = await _fixture.StartContainerAsync(9090);

        // Then HTTP clients can connect to http://localhost:9090
        // And requests to configured paths receive configured responses
        var responseBody = await httpClient.WaitForOkResponseBodyAsync(healthUri, TimeSpan.FromSeconds(10));
        Assert.Equal("healthy", responseBody);
    }

    [Example("Service reports readiness for test traffic")]
    public async Task ServiceReportsReadinessForTestTraffic()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync(9090);

        // When the operator asks for the service status
        using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        var responseBody = await httpClient.WaitForOkResponseBodyAsync(new Uri("http://127.0.0.1:9090/status"), TimeSpan.FromSeconds(10));

        // Then the status indicates the service is ready
        // And the status includes the base URL http://localhost:9090
        using var json = JsonDocument.Parse(responseBody);
        Assert.True(json.RootElement.GetProperty("ready").GetBoolean());
        Assert.Equal("http://localhost:9090", json.RootElement.GetProperty("baseUrl").GetString());

    }
}

[Feature("Run the stub service for acceptance tests")]
[Rule("The service can be stopped cleanly")]
[Collection("RunStubService")]
public class TheServiceCanBeStoppedCleanly : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public TheServiceCanBeStoppedCleanly(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Stop releases the port")]
    public async Task StopReleasesThePort()
    {
        // Given the stub service is running on port 9090
        var container = await _fixture.StartContainerAsync(9090);
        var statusUri = new Uri("http://127.0.0.1:9090/status");

        // When the operator stops the stub service
        await container.DisposeAsync();

        // Then HTTP clients cannot connect to http://localhost:9090
        // And the status indicates the service is not ready
        using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        Assert.False(await httpClient.IsReachableAsync(statusUri));

    }
}

[Feature("Run the stub service for acceptance tests")]
[Rule("Only one listener may bind to a given port at a time")]
[Collection("RunStubService")]
public class OnlyOneListenerMayBindToAGivenPortAtATime : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public OnlyOneListenerMayBindToAGivenPortAtATime(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Second instance on same port is rejected")]
    public async Task SecondInstanceOnSamePortIsRejected()
    {
        // Given the stub service is already running on port 9090
        await using var firstContainer = await _fixture.StartContainerAsync(9090);

        // When the operator attempts to start another stub service on port 9090
        var exception = await Assert.ThrowsAsync<Xunit.Sdk.XunitException>(async () => 
        {
            await using var secondContainer = await _fixture.StartContainerAsync(9090);
        });

        // Then the start attempt fails with a clear error
        Assert.Contains("Command failed", exception.Message);
        Assert.Contains("9090", exception.Message);

        // And the existing service on port 9090 continues to accept requests
        using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        var responseBody = await httpClient.WaitForOkResponseBodyAsync(new Uri("http://127.0.0.1:9090/status"), TimeSpan.FromSeconds(10));
        using var json = JsonDocument.Parse(responseBody);
        Assert.True(json.RootElement.GetProperty("ready").GetBoolean());
        Assert.Equal("http://localhost:9090", json.RootElement.GetProperty("baseUrl").GetString());
    }
}
