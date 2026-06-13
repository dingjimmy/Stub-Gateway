// Feature: Support path patterns for services with variable identifiers
// Spec: specs/path-patterns.spec
namespace StubGateway.AcceptanceTests.PathPatterns;

[Feature("Support path patterns for services with variable identifiers")]
[Rule("Stubs can match paths with placeholders")]
public class StubsCanMatchPathsWithPlaceholders
{
    [Example("Single path segment variable", skip: "Not yet implemented")]
    public Task SinglePathSegmentVariable()
    {
        // Given a stub matches GET /users/{id} and returns status 200 with body "user:{id}"
        // When a client sends GET http://localhost:9090/users/42
        // Then the client receives HTTP status 200
        // And the response body is "user:42"

        return Task.CompletedTask;
    }

    [Example("Multiple segments", skip: "Not yet implemented")]
    public Task MultipleSegments()
    {
        // Given a stub matches GET /accounts/{accountId}/orders/{orderId} returning status 200
        // When a client sends GET http://localhost:9090/accounts/A1/orders/O9
        // Then the client receives HTTP status 200

        return Task.CompletedTask;
    }
}

[Feature("Support path patterns for services with variable identifiers")]
[Rule("More specific stubs take precedence over general patterns when both could match")]
public class MoreSpecificStubsTakePrecedenceOverGeneralPatternsWhenBothCouldMatch
{
    [Example("Exact path wins over pattern", skip: "Not yet implemented")]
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
