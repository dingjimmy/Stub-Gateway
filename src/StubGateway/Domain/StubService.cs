namespace StubGateway.Domain;

/// <summary>
/// Defines an exact request match and its static response.
/// </summary>
public sealed record StubDefinition(string? Method, string? Path, int? Status, string? Body);

/// <summary>
/// Represents a configured stub.
/// </summary>
public sealed record Stub(Guid Id, string Method, string Path, int Status, string Body);

/// <summary>
/// Identifies a field in a stub definition.
/// </summary>
public enum StubField
{
    Method,
    Path,
    Status,
    Body
}

/// <summary>
/// Represents the possible outcomes of creating a stub.
/// </summary>
public union StubCreationResult(StubCreated, StubExists, StubInvalid);

/// <summary>
/// A stub was created.
/// </summary>
public record StubCreated(Stub Stub);

/// <summary>
/// A stub already exists for the same method and path.
/// </summary>
public sealed record StubExists;

/// <summary>
/// The stub definition is invalid.
/// </summary>
public sealed record StubInvalid(IReadOnlyDictionary<StubField, string[]> Errors);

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
    /// Finds a stub by its identifier, or returns null if it does not exist.
    /// </summary>
    Stub? Find(Guid id);

    /// <summary>
    /// Finds a stub by method and path, or returns null if none matches.
    /// </summary>
    Stub? Find(string method, string path);
}

/// <summary>
/// Stores configured stubs in memory for concurrent access.
/// </summary>
public sealed class StubService : IStubService
{
    private readonly Lock _lock = new();
    private readonly Dictionary<Guid, Stub> _stubs = new();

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

        lock (_lock)
        {
            if (FindMatch(definition.Method!, definition.Path!) is not null)
            {
                return new StubExists();
            }

            var stub = new Stub(Guid.NewGuid(), definition.Method!, definition.Path!, definition.Status!.Value, definition.Body!);
            _stubs.Add(stub.Id, stub);
            return new StubCreated(stub);
        }
    }

    /// <summary>
    /// Finds a stub by its identifier, or returns null if it does not exist.
    /// </summary>
    public Stub? Find(Guid id)
    {
        lock (_lock)
        {
            return _stubs.GetValueOrDefault(id);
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

    private Stub? FindMatch(string method, string path) =>
        _stubs.Values.FirstOrDefault(stub =>
            string.Equals(stub.Method, method, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(stub.Path, path, StringComparison.Ordinal));
}
