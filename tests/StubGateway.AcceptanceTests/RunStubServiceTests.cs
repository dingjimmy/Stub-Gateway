// Feature: Run the stub service for acceptance tests
// Spec: specs/run-stub-service.spec
namespace StubGateway.AcceptanceTests.RunStubService;

[Feature("Run the stub service for acceptance tests")]
[Rule("The service exposes a reachable HTTP endpoint for tests")]
public class TheServiceExposesAReachableHttpEndpointForTests
{
    [Example("Start listening on a chosen port", skip: "Not yet implemented")]
    public Task StartListeningOnAChosenPort()
    {
        // Given no stub service is listening on port 9090
        // When the operator starts the stub service on port 9090
        // Then HTTP clients can connect to http://localhost:9090
        // And requests to configured paths receive configured responses

        return Task.CompletedTask;
    }

    [Example("Service reports readiness for test traffic", skip: "Not yet implemented")]
    public Task ServiceReportsReadinessForTestTraffic()
    {
        // Given the stub service is running on port 9090
        // When the operator asks for the service status
        // Then the status indicates the service is ready
        // And the status includes the base URL http://localhost:9090

        return Task.CompletedTask;
    }
}

[Feature("Run the stub service for acceptance tests")]
[Rule("The service can be stopped cleanly")]
public class TheServiceCanBeStoppedCleanly
{
    [Example("Stop releases the port", skip: "Not yet implemented")]
    public Task StopReleasesThePort()
    {
        // Given the stub service is running on port 9090
        // When the operator stops the stub service
        // Then HTTP clients cannot connect to http://localhost:9090
        // And the status indicates the service is not ready

        return Task.CompletedTask;
    }
}

[Feature("Run the stub service for acceptance tests")]
[Rule("Only one listener may bind to a given port at a time")]
public class OnlyOneListenerMayBindToAGivenPortAtATime
{
    [Example("Second instance on same port is rejected", skip: "Not yet implemented")]
    public Task SecondInstanceOnSamePortIsRejected()
    {
        // Given the stub service is already running on port 9090
        // When the operator attempts to start another stub service on port 9090
        // Then the start attempt fails with a clear error
        // And the existing service on port 9090 continues to accept requests

        return Task.CompletedTask;
    }
}
