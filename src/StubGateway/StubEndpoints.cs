using Microsoft.AspNetCore.Http.HttpResults;

namespace StubGateway;

public static class StubEndpoints
{
    public static void MapStubEndpoints(this WebApplication app)
    {
        app.MapPost("/__admin/stubs", Results<Created<StubResponse>, ValidationProblem, Conflict<string>> (
            CreateStubRequest request, IStubService stubs) =>
        {
            var errors = new Dictionary<string, string[]>();
            if (string.IsNullOrEmpty(request.Method) || !request.Method.All(IsMethodCharacter))
            {
                errors["method"] = ["A valid HTTP method is required."];
            }

            if (string.IsNullOrEmpty(request.Path) || !request.Path.StartsWith('/') ||
                request.Path.Contains('?') || request.Path.Contains('#') ||
                request.Path.Any(char.IsControl))
            {
                errors["path"] = ["An absolute path without a query string or fragment is required."];
            }
            else if (request.Path.Equals("/health", StringComparison.OrdinalIgnoreCase) ||
                     request.Path.Equals("/status", StringComparison.OrdinalIgnoreCase) ||
                     request.Path.Equals("/__admin", StringComparison.OrdinalIgnoreCase) ||
                     request.Path.StartsWith("/__admin/", StringComparison.OrdinalIgnoreCase))
            {
                errors["path"] = ["The path is reserved for the service."];
            }

            if (request.Status is not (>= 200 and <= 599))
            {
                errors["status"] = ["A response status between 200 and 599 is required."];
            }
            else if (request.Status is 204 or 205 or 304 && !string.IsNullOrEmpty(request.Body))
            {
                errors["body"] = ["This response status does not permit a body."];
            }

            if (request.Body is null)
            {
                errors["body"] = ["A response body is required; use an empty string for no body."];
            }

            if (errors.Count > 0)
            {
                return TypedResults.ValidationProblem(errors);
            }

            var stub = new StubResponse(Guid.NewGuid(), request.Method!, request.Path!, request.Status!.Value, request.Body!);
            if (!stubs.TryAdd(stub))
            {
                return TypedResults.Conflict("A stub already exists for this method and path.");
            }

            return TypedResults.Created($"/__admin/stubs/{stub.Id}", stub);
        });

        app.MapGet("/__admin/stubs/{id:guid}", Results<Ok<StubResponse>, NotFound> (Guid id, IStubService stubs) =>
        {
            var stub = stubs.Find(id);
            return stub is null ? TypedResults.NotFound() : TypedResults.Ok(stub);
        });

        app.MapFallback("/{**path}", (HttpContext context, IStubService stubs) =>
        {
            var stub = stubs.Find(context.Request.Method, context.Request.Path.Value ?? "/");
            return stub is null
                ? Results.NotFound()
                : Results.Text(stub.Body, statusCode: stub.Status);
        });
    }

    private static bool IsMethodCharacter(char character) =>
        char.IsAsciiLetterOrDigit(character) || "!#$%&'*+-.^_`|~".Contains(character);
}
