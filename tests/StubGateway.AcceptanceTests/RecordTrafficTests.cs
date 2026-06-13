// Feature: Record traffic for assertions in acceptance tests
// Spec: specs/record-traffic.spec
namespace StubGateway.AcceptanceTests.RecordTraffic;

[Feature("Record traffic for assertions in acceptance tests")]
[Rule("Every received request can be recorded when recording is enabled")]
public class EveryReceivedRequestCanBeRecordedWhenRecordingIsEnabled
{
    [Example("Record method, path, headers, and body", skip: "Not yet implemented")]
    public Task RecordMethodPathHeadersAndBody()
    {
        // Given recording is enabled
        // And a stub exists for POST /callback returning status 200
        // When a client sends POST http://localhost:9090/callback with header X-Signature: abc and body "payload"
        // Then the operator can retrieve a recording that includes method POST, path /callback, header X-Signature: abc, and body "payload"

        return Task.CompletedTask;
    }
}

[Feature("Record traffic for assertions in acceptance tests")]
[Rule("Recordings are ordered by arrival time")]
public class RecordingsAreOrderedByArrivalTime
{
    [Example("Multiple requests preserve order", skip: "Not yet implemented")]
    public Task MultipleRequestsPreserveOrder()
    {
        // Given recording is enabled
        // When a client sends GET http://localhost:9090/a
        // And then sends GET http://localhost:9090/b
        // Then the recordings list shows /a before /b

        return Task.CompletedTask;
    }
}

[Feature("Record traffic for assertions in acceptance tests")]
[Rule("Recordings can be cleared between tests")]
public class RecordingsCanBeClearedBetweenTests
{
    [Example("Reset recordings", skip: "Not yet implemented")]
    public Task ResetRecordings()
    {
        // Given recordings exist from previous requests
        // When the operator clears all recordings
        // Then the recordings list is empty
        // And new requests produce new recordings starting from the first position

        return Task.CompletedTask;
    }
}

[Feature("Record traffic for assertions in acceptance tests")]
[Rule("Recordings can be filtered for test assertions")]
public class RecordingsCanBeFilteredForTestAssertions
{
    [Example("Filter by path", skip: "Not yet implemented")]
    public Task FilterByPath()
    {
        // Given recordings exist for GET /a and POST /b
        // When the operator requests recordings for path /b
        // Then only the POST /b recording is returned

        return Task.CompletedTask;
    }
}
