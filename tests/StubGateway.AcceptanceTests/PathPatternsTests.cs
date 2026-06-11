// Feature: Support path patterns for services with variable identifiers
// Spec: specs/path-patterns.spec
namespace StubGateway.AcceptanceTests.PathPatterns;

public class StubsCanMatchPathsWithPlaceholders
{
    [Fact(Skip = "Not yet implemented")]
    public Task SinglePathSegmentVariable()
    {
        // Given a stub matches GET /users/{id} and returns status 200 with body "user:{id}"
        // When a client sends GET http://localhost:9090/users/42
        // Then the client receives HTTP status 200
        // And the response body is "user:42"

        return Task.CompletedTask;
    }

    [Fact(Skip = "Not yet implemented")]
    public Task MultipleSegments()
    {
        // Given a stub matches GET /accounts/{accountId}/orders/{orderId} returning status 200
        // When a client sends GET http://localhost:9090/accounts/A1/orders/O9
        // Then the client receives HTTP status 200

        return Task.CompletedTask;
    }
}

public class MoreSpecificStubsTakePrecedenceOverGeneralPatternsWhenBothCouldMatch
{
    [Fact(Skip = "Not yet implemented")]
    public Task ExactPathWinsOverPattern()
    {
        // Given a stub for GET /users/99 returns body "special"
        // And a stub for GET /users/{id} returns body "generic"
        // When a client sends GET http://localhost:9090/users/99
        // Then the client receives body "special"
        // When a client sends GET http://localhost:9090/users/100
        // Then the client receives body "generic"

        return Task.CompletedTask;
    }
}
