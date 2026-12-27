using System.Collections.Frozen;

namespace StubGateway.Domain;

/// <summary>
/// Defines an exact request match and its static response.
/// </summary>
public sealed record StubDefinition(
    string? Method,
    string? Path,
    int? Status,
    string? Body,
    IReadOnlyDictionary<string, string?>? Query = null,
    IReadOnlyDictionary<string, string?>? Headers = null,
    string? BodyContains = null,
    IReadOnlyDictionary<string, string?>? ResponseHeaders = null);

/// <summary>
/// Represents a configured stub.
/// </summary>
public sealed record Stub(
    Guid Id,
    string Method,
    string Path,
    int Status,
    string Body,
    IReadOnlyDictionary<string, string?>? Query = null,
    IReadOnlyDictionary<string, string?>? Headers = null,
    string? BodyContains = null,
    IReadOnlyDictionary<string, string?>? ResponseHeaders = null);

/// <summary>
/// Identifies a field in a stub definition.
/// </summary>
public enum StubField
{
    Method,
    Path,
    Status,
    Body,
    Query,
    Headers,
    ResponseHeaders
}

/// <summary>
/// Provides operations to register and find configured stubs.
/// </summary>
public interface IStubService
{
    /// <summary>
    /// Creates a stub or returns a duplicate or validation outcome.
    /// </summary>
    StubCreationResult Create(StubDefinition definition);

    /// <summary>
    /// Replaces a stub by its identifier or returns a duplicate or validation outcome.
    /// </summary>
    StubUpdateResult Update(Guid id, StubDefinition definition);

    /// <summary>
    /// Removes a stub by its identifier and returns whether it existed.
    /// </summary>
    bool Delete(Guid id);

    /// <summary>
    /// Finds a stub by its identifier, or returns null if it does not exist.
    /// </summary>
    Stub? Find(Guid id);

    /// <summary>
    /// Finds a stub by method and path, or returns null if none matches.
    /// </summary>
    Stub? Find(string method, string path);

    /// <summary>
    /// Finds a stub matching the method, path, and required query parameters.
    /// </summary>
    Stub? Find(string method, string path, IReadOnlyDictionary<string, string?[]> query);

    /// <summary>
    /// Finds a stub matching the method, path, query parameters, and headers.
    /// </summary>
    Stub? Find(
        string method,
        string path,
        IReadOnlyDictionary<string, string?[]> query,
        IReadOnlyDictionary<string, string?> headers);

    /// <summary>
    /// Finds a stub matching the method, path, query parameters, headers, and body content.
    /// </summary>
    Stub? Find(
        string method,
        string path,
        IReadOnlyDictionary<string, string?[]> query,
        IReadOnlyDictionary<string, string?> headers,
        string requestBody);
}

/// <summary>
/// Stores configured stubs in memory for concurrent access.
/// </summary>
public sealed class StubService : IStubService
{
    private readonly Lock _lock = new();
    private readonly List<Stub> _stubs = [];

    /// <summary>
    /// Creates a stub or returns a duplicate or validation outcome.
    /// </summary>
    public StubCreationResult Create(StubDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        var errors = StubRequestValidator.Validate(definition);
        if (errors.Count > 0)
        {
            return new StubInvalid(errors);
        }

        var query = definition.Query?.ToFrozenDictionary(StringComparer.Ordinal);
        var headers = definition.Headers?.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
        var responseHeaders = definition.ResponseHeaders?.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

        lock (_lock)
        {
            if (_stubs.Any(stub =>
                MatchesMethodAndPath(stub, definition.Method!, definition.Path!) &&
                SameQueryCriteria(stub.Query, query) &&
                SameHeaderCriteria(stub.Headers, headers) &&
                string.Equals(stub.BodyContains, definition.BodyContains, StringComparison.Ordinal)))
            {
                return new StubExists();
            }

            var stub = new Stub(
                Guid.NewGuid(), definition.Method!, definition.Path!, definition.Status!.Value, definition.Body!,
                query, headers, definition.BodyContains, responseHeaders);
            _stubs.Add(stub);
            return new StubCreated(stub);
        }
    }

    /// <summary>
    /// Replaces a stub by its identifier or returns a duplicate or validation outcome.
    /// </summary>
    public StubUpdateResult Update(Guid id, StubDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        var errors = StubRequestValidator.Validate(definition);
        if (errors.Count > 0)
        {
            return new StubInvalid(errors);
        }

        var query = definition.Query?.ToFrozenDictionary(StringComparer.Ordinal);
        var headers = definition.Headers?.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
        var responseHeaders = definition.ResponseHeaders?.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

        lock (_lock)
        {
            var index = _stubs.FindIndex(stub => stub.Id == id);
            if (index < 0)
            {
                return new StubNotFound();
            }

            if (_stubs.Any(stub =>
                stub.Id != id &&
                MatchesMethodAndPath(stub, definition.Method!, definition.Path!) &&
                SameQueryCriteria(stub.Query, query) &&
                SameHeaderCriteria(stub.Headers, headers) &&
                string.Equals(stub.BodyContains, definition.BodyContains, StringComparison.Ordinal)))
            {
                return new StubExists();
            }

            var updated = new Stub(
                id, definition.Method!, definition.Path!, definition.Status!.Value, definition.Body!,
                query, headers, definition.BodyContains, responseHeaders);
            _stubs[index] = updated;
            return new StubUpdated(updated);
        }
    }

    /// <summary>
    /// Removes a stub by its identifier and returns whether it existed.
    /// </summary>
    public bool Delete(Guid id)
    {
        lock (_lock)
        {
            var index = _stubs.FindIndex(stub => stub.Id == id);
            if (index < 0)
            {
                return false;
            }

            _stubs.RemoveAt(index);
            return true;
        }
    }

    /// <summary>
    /// Finds a stub by its identifier, or returns null if it does not exist.
    /// </summary>
    public Stub? Find(Guid id)
    {
        lock (_lock)
        {
            return _stubs.FirstOrDefault(stub => stub.Id == id);
        }
    }

    /// <summary>
    /// Finds a stub by method and path, or returns null if none matches.
    /// </summary>
    public Stub? Find(string method, string path)
    {
        lock (_lock)
        {
            return FindMatch(method, path);
        }
    }

    /// <summary>
    /// Finds a stub matching the method, path, and required query parameters.
    /// </summary>
    public Stub? Find(string method, string path, IReadOnlyDictionary<string, string?[]> query)
        => Find(method, path, query, new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase));

    /// <summary>
    /// Finds a stub matching the method, path, query parameters, and headers.
    /// </summary>
    public Stub? Find(
        string method,
        string path,
        IReadOnlyDictionary<string, string?[]> query,
        IReadOnlyDictionary<string, string?> headers)
        => Find(method, path, query, headers, string.Empty);

    /// <summary>
    /// Finds a stub matching the method, path, query parameters, headers, and body content.
    /// </summary>
    public Stub? Find(
        string method,
        string path,
        IReadOnlyDictionary<string, string?[]> query,
        IReadOnlyDictionary<string, string?> headers,
        string requestBody)
    {
        lock (_lock)
        {
            return _stubs.FirstOrDefault(stub =>
                MatchesMethodAndPath(stub, method, path) &&
                (stub.Query is null || stub.Query.All(required =>
                    query.TryGetValue(required.Key, out var values) &&
                    values.Any(value => string.Equals(value, required.Value, StringComparison.Ordinal)))) &&
                (stub.Headers is null || stub.Headers.All(required =>
                    headers.TryGetValue(required.Key, out var value) &&
                    string.Equals(value, required.Value, StringComparison.Ordinal))) &&
                (stub.BodyContains is null ||
                    requestBody.Contains(stub.BodyContains, StringComparison.Ordinal)));
        }
    }

    private Stub? FindMatch(string method, string path) =>
        _stubs.FirstOrDefault(stub => MatchesMethodAndPath(stub, method, path));

    private static bool MatchesMethodAndPath(Stub stub, string method, string path) =>
        string.Equals(stub.Method, method, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(stub.Path, path, StringComparison.Ordinal);

    private static bool SameQueryCriteria(
        IReadOnlyDictionary<string, string?>? first,
        IReadOnlyDictionary<string, string?>? second) =>
        (first?.Count ?? 0) == (second?.Count ?? 0) &&
        (first is null || first.All(parameter =>
            second is not null && second.TryGetValue(parameter.Key, out var value) &&
            string.Equals(parameter.Value, value, StringComparison.Ordinal)));

    private static bool SameHeaderCriteria(
        IReadOnlyDictionary<string, string?>? first,
        IReadOnlyDictionary<string, string?>? second) =>
        (first?.Count ?? 0) == (second?.Count ?? 0) &&
        (first is null || first.All(parameter =>
            second is not null && second.TryGetValue(parameter.Key, out var value) &&
            string.Equals(parameter.Value, value, StringComparison.Ordinal)));
}
