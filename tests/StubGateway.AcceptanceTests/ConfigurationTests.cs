// Feature: Prepare and reset configuration for repeatable test runs
// Spec: specs/configuration.spec
namespace StubGateway.AcceptanceTests.Configuration;

public class TheFullStubConfigurationCanBeExportedAndImported
{
    [Fact(Skip = "Not yet implemented")]
    public Task ExportCapturesAllStubs()
    {
        // Given stubs exist for GET /one and POST /two
        // When the operator exports the configuration
        // Then the export includes both stubs with their match rules and responses

        return Task.CompletedTask;
    }

    [Fact(Skip = "Not yet implemented")]
    public Task ImportRestoresBehaviour()
    {
        // Given an exported configuration file from a previous environment
        // When the operator imports that configuration into a running stub service on port 9090
        // Then a client request that matched in the source environment receives the same status and body on port 9090

        return Task.CompletedTask;
    }
}

public class ConfigurationCanBeResetToAKnownEmptyBaseline
{
    [Fact(Skip = "Not yet implemented")]
    public Task ClearAllStubsAndRecordings()
    {
        // Given stubs and recordings exist
        // When the operator resets configuration to empty
        // Then no stubs are defined
        // And no recordings remain
        // And unmatched requests receive HTTP status 404

        return Task.CompletedTask;
    }
}

public class InvalidConfigurationIsRejectedWithoutPartialApplication
{
    [Fact(Skip = "Not yet implemented")]
    public Task RejectStubWithNoResponseStatus()
    {
        // Given the operator submits a new stub with a path but no response status
        // When the operator attempts to save the stub
        // Then the save fails with a clear validation error
        // And no change is applied to live behaviour

        return Task.CompletedTask;
    }
}
