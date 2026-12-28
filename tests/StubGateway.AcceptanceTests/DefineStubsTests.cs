// Feature: Define stubs that map requests to predetermined responses
// Spec: specs/define-stubs.spec
using System.Net;
using System.Net.Http.Json;

namespace StubGateway.AcceptanceTests.DefineStubs;

[Feature("Define stubs that map requests to predetermined responses")]
[Rule("A stub is identified by how incoming requests are matched")]
public class AStubIsIdentifiedByHowIncomingRequestsAreMatched : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public AStubIsIdentifiedByHowIncomingRequestsAreMatched(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Match by HTTP method and path")]
    public async Task MatchByHttpMethodAndPath()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub is configured for GET /payments/123 with response status 200 and body "paid"
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/payments/123",
            status = 200,
            body = "paid"
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        // When a client sends GET http://localhost:9090/payments/123
        using var response = await client.GetAsync("/payments/123");

        // Then the client receives HTTP status 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // And the response body is "paid"
        Assert.Equal("paid", await response.Content.ReadAsStringAsync());
    }

    [Example("Different methods on the same path are distinct")]
    public async Task DifferentMethodsOnTheSamePathAreDistinct()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub is configured for GET /resource returning 200
        using var getRegistration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/resource",
            status = 200,
            body = ""
        });
        Assert.Equal(HttpStatusCode.Created, getRegistration.StatusCode);

        // And a stub is configured for POST /resource returning 201
        using var postRegistration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "POST",
            path = "/resource",
            status = 201,
            body = ""
        });
        Assert.Equal(HttpStatusCode.Created, postRegistration.StatusCode);

        // When a client sends POST http://localhost:9090/resource
        using var postResponse = await client.PostAsync("/resource", null);

        // Then the client receives HTTP status 201
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        // When a client sends GET http://localhost:9090/resource
        using var getResponse = await client.GetAsync("/resource");

        // Then the client receives HTTP status 200
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }
}

[Feature("Define stubs that map requests to predetermined responses")]
[Rule("Stubs can match query strings when specified")]
public class StubsCanMatchQueryStringsWhenSpecified : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public StubsCanMatchQueryStringsWhenSpecified(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Match by query parameters")]
    public async Task MatchByQueryParameters()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub is configured for "GET /search?q=hello" with response status "200" and body "results-for-hello"
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/search",
            query = new { q = "hello" },
            status = 200,
            body = "results-for-hello"
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        // When a client sends GET http://localhost:9090/search?q=hello
        using var matchingResponse = await client.GetAsync("/search?q=hello");

        // Then the client receives response body "results-for-hello"
        Assert.Equal("results-for-hello", await matchingResponse.Content.ReadAsStringAsync());
    }

    [Example("Different query parameters on the same path are distinct")]
    public async Task DifferentQueryParametersOnTheSamePathAreDistinct()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub is configured for "GET /search?q=hello" with response status "200" and body "results-for-hello"
        using var helloRegistration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/search",
            query = new { q = "hello" },
            status = 200,
            body = "results-for-hello"
        });
        Assert.Equal(HttpStatusCode.Created, helloRegistration.StatusCode);

        // And a stub is configured for "GET /search?q=world" with response status "200" and body "results-for-world"
        using var worldRegistration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/search",
            query = new { q = "world" },
            status = 200,
            body = "results-for-world"
        });
        Assert.Equal(HttpStatusCode.Created, worldRegistration.StatusCode);

        // When a client sends GET requests to /search?q=hello and /search?q=world
        using var helloResponse = await client.GetAsync("/search?q=hello");
        using var worldResponse = await client.GetAsync("/search?q=world");

        // Then the client receives HTTP status 200 and body "results-for-hello" for the hello request
        Assert.Equal(HttpStatusCode.OK, helloResponse.StatusCode);
        var helloBody = await helloResponse.Content.ReadAsStringAsync();
        Assert.Equal("results-for-hello", helloBody);

        // And the client receives HTTP status 200 and body "results-for-world" for the world request
        Assert.Equal(HttpStatusCode.OK, worldResponse.StatusCode);
        var worldBody = await worldResponse.Content.ReadAsStringAsync();
        Assert.Equal("results-for-world", worldBody);
    }
}

[Feature("Define stubs that map requests to predetermined responses")]
[Rule("Stubs can match request headers when specified")]
public class StubsCanMatchRequestHeadersWhenSpecified : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public StubsCanMatchRequestHeadersWhenSpecified(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Match by header")]
    public async Task MatchByHeader()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub matches POST /orders with header Authorization: Bearer test-token and response status 201
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "POST",
            path = "/orders",
            headers = new { Authorization = "Bearer test-token" },
            status = 201,
            body = ""
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        // When a client sends POST http://localhost:9090/orders with header Authorization: Bearer test-token
        using var matchingRequest = new HttpRequestMessage(HttpMethod.Post, "/orders");
        matchingRequest.Headers.TryAddWithoutValidation("Authorization", "Bearer test-token");
        using var matchingResponse = await client.SendAsync(matchingRequest);

        // Then the client receives HTTP status 201
        Assert.Equal(HttpStatusCode.Created, matchingResponse.StatusCode);
    }

    [Example("Different header values on the same path are distinct")]
    public async Task DifferentHeaderValuesOnTheSamePathAreDistinct()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub matches POST /orders with header X-Tenant: north and response status 201 and body "north-order"
        using var northRegistration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "POST",
            path = "/orders",
            headers = new Dictionary<string, string?> { ["X-Tenant"] = "north" },
            status = 201,
            body = "north-order"
        });
        Assert.Equal(HttpStatusCode.Created, northRegistration.StatusCode);

        // And a stub matches POST /orders with header X-Tenant: south and response status 202 and body "south-order"
        using var southRegistration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "POST",
            path = "/orders",
            headers = new Dictionary<string, string?> { ["X-Tenant"] = "south" },
            status = 202,
            body = "south-order"
        });
        Assert.Equal(HttpStatusCode.Created, southRegistration.StatusCode);

        // When a client sends POST requests to /orders with header X-Tenant: north and X-Tenant: south
        using var northRequest = new HttpRequestMessage(HttpMethod.Post, "/orders");
        northRequest.Headers.TryAddWithoutValidation("X-Tenant", "north");
        using var northResponse = await client.SendAsync(northRequest);

        using var southRequest = new HttpRequestMessage(HttpMethod.Post, "/orders");
        southRequest.Headers.TryAddWithoutValidation("X-Tenant", "south");
        using var southResponse = await client.SendAsync(southRequest);

        // Then the client receives HTTP status 201 and body "north-order" for the north request
        Assert.Equal(HttpStatusCode.Created, northResponse.StatusCode);
        Assert.Equal("north-order", await northResponse.Content.ReadAsStringAsync());

        // And the client receives HTTP status 202 and body "south-order" for the south request
        Assert.Equal(HttpStatusCode.Accepted, southResponse.StatusCode);
        Assert.Equal("south-order", await southResponse.Content.ReadAsStringAsync());
    }
}

[Feature("Define stubs that map requests to predetermined responses")]
[Rule("Stubs can match request body content when specified")]
public class StubsCanMatchRequestBodyContentWhenSpecified : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public StubsCanMatchRequestBodyContentWhenSpecified(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Match JSON body")]
    public async Task MatchJsonBody()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub matches POST /webhook with body containing "event":"order.created" and response status 202
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "POST",
            path = "/webhook",
            bodyContains = "\"event\":\"order.created\"",
            status = 202,
            body = ""
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        // When a client sends POST http://localhost:9090/webhook with body {"event":"order.created"}
        using var matchingResponse = await client.PostAsJsonAsync("/webhook", new { @event = "order.created" });

        // Then the client receives HTTP status 202
        Assert.Equal(HttpStatusCode.Accepted, matchingResponse.StatusCode);

        // When a client sends POST http://localhost:9090/webhook with body {"event":"order.cancelled"}
        using var unmatchedResponse = await client.PostAsJsonAsync("/webhook", new { @event = "order.cancelled" });

        // Then the client receives HTTP status 404
        Assert.Equal(HttpStatusCode.NotFound, unmatchedResponse.StatusCode);

        // And the response indicates no matching stub was found
        Assert.Contains(
            "no matching stub",
            await unmatchedResponse.Content.ReadAsStringAsync(),
            StringComparison.OrdinalIgnoreCase);

    }
}

[Feature("Define stubs that map requests to predetermined responses")]
[Rule("Each stub defines a complete HTTP response")]
public class EachStubDefinesACompleteHttpResponse : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public EachStubDefinesACompleteHttpResponse(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Return status, headers, and body")]
    public async Task ReturnStatusHeadersAndBody()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub for GET /profile returns status 200, header Content-Type: application/json, and body {"id":1}
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/profile",
            status = 200,
            responseHeaders = new Dictionary<string, string> { ["Content-Type"] = "application/json" },
            body = "{\"id\":1}"
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        // When a client sends GET http://localhost:9090/profile
        using var response = await client.GetAsync("/profile");

        // Then the client receives HTTP status 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // And the response includes header Content-Type: application/json
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        // And the response body is {"id":1}
        Assert.Equal("{\"id\":1}", await response.Content.ReadAsStringAsync());

    }

    [Example("Return empty body")]
    public async Task ReturnEmptyBody()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub for DELETE /session/abc returns status 204 with no body
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "DELETE",
            path = "/session/abc",
            status = 204,
            body = ""
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        // When a client sends DELETE http://localhost:9090/session/abc
        using var response = await client.DeleteAsync("/session/abc");

        // Then the client receives HTTP status 204
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // And the response has an empty body
        Assert.Equal(string.Empty, await response.Content.ReadAsStringAsync());

    }
}

[Feature("Define stubs that map requests to predetermined responses")]
[Rule("Unmatched requests are observable failures for tests")]
public class UnmatchedRequestsAreObservableFailuresForTests : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public UnmatchedRequestsAreObservableFailuresForTests(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("No stub configured")]
    public async Task NoStubConfigured()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And no stub is configured for 'GET /unknown'

        // When a client sends GET http://localhost:9090/unknown
        using var response = await client.GetAsync("/unknown");

        // Then the client receives HTTP status 404
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        // And the response indicates no matching stub was found
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("no matching stub", body, StringComparison.OrdinalIgnoreCase);
    }

    [Example("No stub configured for different query parameters")]
    public async Task NoMatchForDifferentQueryParameters()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub is configured for "GET /search?q=hello" with response body "results-for-hello"
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/search",
            query = new { q = "hello" },
            status = 200,
            body = "results-for-hello"
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        // When a client sends request to same path, but with different query parameters
        using var response = await client.GetAsync("/search?q=world");

        // Then the client receives HTTP status 404
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        // And the response indicates no matching stub was found
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("no matching stub", body, StringComparison.OrdinalIgnoreCase);
    }

    [Example("No stub configured for different headers")]
    public async Task NoStubConfiguredForDifferentHeaders()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub matches POST /orders with header Authorization: Bearer test-token and response status 201
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "POST",
            path = "/orders",
            headers = new { Authorization = "Bearer test-token" },
            status = 201,
            body = ""
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        // When a client sends POST http://localhost:9090/orders without header Authorization
        using var response = await client.PostAsync("/orders", null);

        // Then the client receives HTTP status 404
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        // And the response indicates no matching stub was found
        Assert.Contains(
            "no matching stub",
            await response.Content.ReadAsStringAsync(),
            StringComparison.OrdinalIgnoreCase);
    }
}

[Feature("Define stubs that map requests to predetermined responses")]
[Rule("Stub updates and removals take effect without restarting the service")]
public class StubUpdatesAndRemovalsTakeEffectWithoutRestartingTheService : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public StubUpdatesAndRemovalsTakeEffectWithoutRestartingTheService(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Update changes behaviour for subsequent requests")]
    public async Task UpdateChangesBehaviourForSubsequentRequests()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub is configured for GET /rate with response status 200 and body "1.0"
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/rate",
            status = 200,
            body = "1.0"
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);
        using var created = System.Text.Json.JsonDocument.Parse(await registration.Content.ReadAsStringAsync());
        var stubId = created.RootElement.GetProperty("id").GetGuid();

        // When the stub is updated to return body "2.0"
        using var update = await client.PutAsJsonAsync($"/__admin/stubs/{stubId}", new
        {
            method = "GET",
            path = "/rate",
            status = 200,
            body = "2.0"
        });
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

        // Then subsequent GET requests to /rate receive HTTP status 200 and body "2.0"
        using var response = await client.GetAsync("/rate");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("2.0", await response.Content.ReadAsStringAsync());
    }

    [Example("Remove stops matching")]
    public async Task RemoveStopsMatching()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // And a stub is configured for GET /temp with response status 200 and body "temporary"
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/temp",
            status = 200,
            body = "temporary"
        });
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);
        using var created = System.Text.Json.JsonDocument.Parse(await registration.Content.ReadAsStringAsync());
        var stubId = created.RootElement.GetProperty("id").GetGuid();

        // When the stub is removed
        using var removal = await client.DeleteAsync($"/__admin/stubs/{stubId}");
        Assert.Equal(HttpStatusCode.NoContent, removal.StatusCode);

        // Then subsequent GET requests to /temp receive HTTP status 404
        using var response = await client.GetAsync("/temp");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        // And the response indicates no matching stub was found
        Assert.Contains(
            "no matching stub",
            await response.Content.ReadAsStringAsync(),
            StringComparison.OrdinalIgnoreCase);
    }
}

[Feature("Define stubs that map requests to predetermined responses")]
[Rule("Service and administrative paths are reserved and cannot be stubbed")]
public class ServiceAndAdministrativePathsAreReservedAndCannotBeStubbed : IClassFixture<ContainerFixture>
{
    private readonly ContainerFixture _fixture;

    public ServiceAndAdministrativePathsAreReservedAndCannotBeStubbed(ContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Example("Reject a stub for /health")]
    public async Task RejectStubForHealth()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // When an attempt is made to register a stub for GET /health
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/health",
            status = 200,
            body = "stubbed"
        });

        // Then the stub registration is rejected with HTTP status 400
        Assert.Equal(HttpStatusCode.BadRequest, registration.StatusCode);

        // And the response indicates that the path is reserved
        Assert.Contains(
            "reserved",
            await registration.Content.ReadAsStringAsync(),
            StringComparison.OrdinalIgnoreCase);

    }

    [Example("Reject a stub for /status")]
    public async Task RejectStubForStatus()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // When an attempt is made to register a stub for GET /status
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/status",
            status = 200,
            body = "stubbed"
        });

        // Then the stub registration is rejected with HTTP status 400
        Assert.Equal(HttpStatusCode.BadRequest, registration.StatusCode);

        // And the response indicates that the path is reserved
        Assert.Contains(
            "reserved",
            await registration.Content.ReadAsStringAsync(),
            StringComparison.OrdinalIgnoreCase);

    }

    [Example("Reject a stub under /__admin/")]
    public async Task RejectStubUnderAdministrativePath()
    {
        // Given the stub service is running on port 9090
        await using var container = await _fixture.StartContainerAsync();
        using var client = new HttpClient { BaseAddress = container.HealthUri, Timeout = TimeSpan.FromSeconds(5) };
        await client.WaitForOkResponseBodyAsync(container.HealthUri, TimeSpan.FromSeconds(30));

        // When an attempt is made to register a stub for GET /__admin/example
        using var registration = await client.PostAsJsonAsync("/__admin/stubs", new
        {
            method = "GET",
            path = "/__admin/example",
            status = 200,
            body = "stubbed"
        });

        // Then the stub registration is rejected with HTTP status 400
        Assert.Equal(HttpStatusCode.BadRequest, registration.StatusCode);

        // And the response indicates that the path is reserved
        Assert.Contains(
            "reserved",
            await registration.Content.ReadAsStringAsync(),
            StringComparison.OrdinalIgnoreCase);

    }
}
