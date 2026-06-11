// Feature: Run the stub service for acceptance tests
// Spec: specs/run-stub-service.spec
namespace StubGateway.AcceptanceTests.RunStubService;

public class TheServiceExposesAReachableHttpEndpointForTests
{
    [Fact(Skip = "Not yet implemented")]
    public Task StartListeningOnAChosenPort()
    {
        // Given no stub service is listening on port 9090
        // When the operator starts the stub service on port 9090
        // Then HTTP clients can connect to http://localhost:9090
        // And requests to configured paths receive configured responses

        return Task.CompletedTask;
    }

    [Fact(Skip = "Not yet implemented")]
    public Task ReportThatTheServiceIsRunning()
    {
        // Given the stub service is running on port 9090
        // When the operator asks for the service status
        // Then the status indicates the service is running
        // And the status includes the base URL http://localhost:9090

        return Task.CompletedTask;
    }
}

public class TheServiceCanBeStoppedCleanly
{
    [Fact(Skip = "Not yet implemented")]
    public Task StopReleasesThePort()
    {
        // Given the stub service is running on port 9090
        // When the operator stops the stub service
        // Then HTTP clients cannot connect to http://localhost:9090
        // And the status indicates the service is not running

        return Task.CompletedTask;
    }
}

public class OnlyOneListenerMayBindToAGivenPortAtATime
{
    [Fact(Skip = "Not yet implemented")]
    public Task SecondInstanceOnSamePortIsRejected()
    {
        // Given the stub service is already running on port 9090
        // When the operator attempts to start another stub service on port 9090
        // Then the start attempt fails with a clear error
        // And the existing service on port 9090 continues to accept requests

        return Task.CompletedTask;
    }
}
