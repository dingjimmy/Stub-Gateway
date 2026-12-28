// Feature: Operate the system through a lightweight management experience
// Spec: specs/management.spec
namespace StubGateway.AcceptanceTests.Management;

[Feature("Operate the system through a lightweight management experience")]
[Rule("An operator can view all active stubs and the service status")]
public class AnOperatorCanViewAllActiveStubsAndTheServiceStatus
{
    [Example("List stubs", skip: "Not yet implemented")]
    public Task ListStubs()
    {
        // Given stubs exist for GET /catalog and POST /pay
        // When the operator opens the management view
        // Then the operator sees both stubs listed with their match criteria and response summary
        // And the operator sees whether the HTTP listener is running and on which base URL

        return Task.CompletedTask;
    }
}

[Feature("Operate the system through a lightweight management experience")]
[Rule("An operator can create and edit stubs without hand-editing raw HTTP traffic")]
public class AnOperatorCanCreateAndEditStubsWithoutHandEditingRawHttpTraffic
{
    [Example("Create stub via management interface", skip: "Not yet implemented")]
    public Task CreateStubViaManagementInterface()
    {
        // Given the stub service is running on port 9090
        // When the operator defines match GET /vat-check and response status 200 with body {"rate":20}
        // And the operator saves the stub
        // Then a client GET http://localhost:9090/vat-check receives status 200 and body {"rate":20}

        return Task.CompletedTask;
    }
}

[Feature("Operate the system through a lightweight management experience")]
[Rule("Management actions intended for automation expose the same outcomes as the UI")]
public class ManagementActionsIntendedForAutomationExposeTheSameOutcomesAsTheUi
{
    [Example("Configure via management API", skip: "Not yet implemented")]
    public Task ConfigureViaManagementApi()
    {
        // Given the stub service exposes a management API
        // When an automated test suite creates a stub for GET /token returning body "test-token" via the management API
        // Then a client GET http://localhost:9090/token receives body "test-token"

        return Task.CompletedTask;
    }
}
