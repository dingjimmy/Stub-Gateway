using Microsoft.AspNetCore.Http.HttpResults;
using StubGateway.Domain;
using System.Text.Json.Serialization;

namespace StubGateway.Api;

/// <summary>
/// Defines the request to create a stub.
/// </summary>
public sealed record CreateStubRequest(
    string? Method,
    string? Path,
    int? Status,
    string? Body,
    Dictionary<string, string?>? Query = null,
    Dictionary<string, string?>? Headers = null,
    string? BodyContains = null,
    Dictionary<string, string?>? ResponseHeaders = null);

/// <summary>
/// Describes a configured stub in the management API.
/// </summary>
public sealed record StubResponse(
    Guid Id,
    string Method,
    string Path,
    int Status,
    string Body,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyDictionary<string, string?>? Query = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyDictionary<string, string?>? Headers = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? BodyContains = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyDictionary<string, string?>? ResponseHeaders = null);

public static class StubEndpoints
{
    public static void MapStubEndpoints(this WebApplication app)
    {
        app.MapPost("/__admin/stubs", Results<Created<StubResponse>, ValidationProblem, Conflict<string>> (
            CreateStubRequest request, IStubService stubs) =>
        {
            var definition = new StubDefinition(
                request.Method, request.Path, request.Status, request.Body, request.Query, request.Headers,
                request.BodyContains, request.ResponseHeaders);

            return stubs.Create(definition) switch
            {
                StubCreated(var stub) => TypedResults.Created($"/__admin/stubs/{stub.Id}", ToResponse(stub)),
                StubExists => TypedResults.Conflict("A stub already exists for this method, path, and query criteria."),
                StubInvalid(var errors) => TypedResults.ValidationProblem(ToHttpErrors(errors)),
                null => throw new InvalidOperationException("Uninitialized stub creation result.")
            };
        });

        app.MapGet("/__admin/stubs/{id:guid}", Results<Ok<StubResponse>, NotFound> (Guid id, IStubService stubs) =>
        {
            var stub = stubs.Find(id);
            return stub is null ? TypedResults.NotFound() : TypedResults.Ok(ToResponse(stub));
        });

        app.MapPut(
            "/__admin/stubs/{id:guid}",
            Results<NoContent, NotFound, ValidationProblem, Conflict<string>> (
                Guid id, CreateStubRequest request, IStubService stubs) =>
            {
                var definition = new StubDefinition(
                    request.Method, request.Path, request.Status, request.Body, request.Query, request.Headers,
                    request.BodyContains, request.ResponseHeaders);

                return stubs.Update(id, definition) switch
                {
                    StubUpdated => TypedResults.NoContent(),
                    StubNotFound => TypedResults.NotFound(),
                    StubInvalid(var errors) => TypedResults.ValidationProblem(ToHttpErrors(errors)),
                    StubExists => TypedResults.Conflict(
                        "A stub already exists for this method, path, and query criteria."),
                    null => throw new InvalidOperationException("Uninitialized stub update result.")
                };
            });

        app.MapDelete("/__admin/stubs/{id:guid}", Results<NoContent, NotFound> (Guid id, IStubService stubs) =>
            stubs.Delete(id) ? TypedResults.NoContent() : TypedResults.NotFound());

        app.MapFallback("/{**path}", HandleStubRequestAsync);
    }

    internal static async Task<IResult> HandleHealthRequestAsync(HttpContext context, IStubService stubs)
    {
        var stub = await FindMatchingStubAsync(context, stubs);
        return stub is null
            ? Results.Text("healthy")
            : await WriteStubResponseAsync(context, stub);
    }

    private static async Task<IResult> HandleStubRequestAsync(HttpContext context, IStubService stubs)
    {
        var stub = await FindMatchingStubAsync(context, stubs);
        return stub is null
            ? Results.Text("No matching stub was found.", statusCode: StatusCodes.Status404NotFound)
            : await WriteStubResponseAsync(context, stub);
    }

    private static async Task<Stub?> FindMatchingStubAsync(HttpContext context, IStubService stubs)
    {
        var query = context.Request.Query.ToDictionary(
            parameter => parameter.Key,
            parameter => parameter.Value.ToArray(),
            StringComparer.Ordinal);
        var headers = context.Request.Headers.ToDictionary(
            header => header.Key,
            header => (string?)header.Value.ToString(),
            StringComparer.OrdinalIgnoreCase);
        using var reader = new StreamReader(context.Request.Body);
        var requestBody = await reader.ReadToEndAsync(context.RequestAborted);

        return stubs.Find(
            context.Request.Method, context.Request.Path.Value ?? "/", query, headers, requestBody);
    }

    private static async Task<IResult> WriteStubResponseAsync(HttpContext context, Stub stub)
    {
        context.Response.StatusCode = stub.Status;
        context.Response.ContentType = "text/plain; charset=utf-8";
        if (stub.ResponseHeaders is not null)
        {
            foreach (var header in stub.ResponseHeaders)
            {
                context.Response.Headers[header.Key] = header.Value;
            }
        }

        if (stub.Status is not (
            StatusCodes.Status204NoContent or StatusCodes.Status205ResetContent or StatusCodes.Status304NotModified))
        {
            await context.Response.WriteAsync(stub.Body, context.RequestAborted);
        }

        return Results.Empty;
    }

    private static StubResponse ToResponse(Stub stub) =>
        new(
            stub.Id, stub.Method, stub.Path, stub.Status, stub.Body, stub.Query, stub.Headers, stub.BodyContains,
            stub.ResponseHeaders);

    private static Dictionary<string, string[]> ToHttpErrors(IReadOnlyDictionary<StubField, string[]> errors) =>
        errors.ToDictionary(
            error => error.Key switch
            {
                StubField.Method => "method",
                StubField.Path => "path",
                StubField.Status => "status",
                StubField.Body => "body",
                StubField.Query => "query",
                StubField.Headers => "headers",
                StubField.ResponseHeaders => "responseHeaders",
                _ => throw new ArgumentOutOfRangeException(nameof(errors), error.Key, "Unknown stub field.")
            },
            error => error.Value);
}
