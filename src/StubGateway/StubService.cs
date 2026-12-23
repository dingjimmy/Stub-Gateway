namespace StubGateway;

/// <summary>
/// Defines an exact request match and its static response.
/// </summary>
public sealed record CreateStubRequest(string? Method, string? Path, int? Status, string? Body);

/// <summary>
/// Describes a configured stub.
/// </summary>
public sealed record StubResponse(Guid Id, string Method, string Path, int Status, string Body);

/// <summary>
/// Provides operations to register and find configured stubs.
/// </summary>
public interface IStubService
{
    /// <summary>
    /// Adds a stub unless its method and path are already configured.
    /// </summary>
    bool TryAdd(StubResponse stub);

    /// <summary>
    /// Finds a stub by its identifier, or returns null if it does not exist.
    /// </summary>
    StubResponse? Find(Guid id);

    /// <summary>
    /// Finds a stub by method and path, or returns null if none matches.
    /// </summary>
    StubResponse? Find(string method, string path);
}

/// <summary>
/// Stores configured stubs in memory for concurrent access.
/// </summary>
public sealed class StubService : IStubService
{
    private readonly Lock _lock = new();
    private readonly Dictionary<Guid, StubResponse> _stubs = new();

    /// <summary>
    /// Adds a stub unless its method and path are already configured.
    /// </summary>
    public bool TryAdd(StubResponse stub)
    {
        lock (_lock)
        {
            if (FindMatch(stub.Method, stub.Path) is not null)
            {
                return false;
            }

            _stubs.Add(stub.Id, stub);
            return true;
        }
    }

    /// <summary>
    /// Finds a stub by its identifier, or returns null if it does not exist.
    /// </summary>
    public StubResponse? Find(Guid id)
    {
        lock (_lock)
        {
            return _stubs.GetValueOrDefault(id);
        }
    }

    /// <summary>
    /// Finds a stub by method and path, or returns null if none matches.
    /// </summary>
    public StubResponse? Find(string method, string path)
    {
        lock (_lock)
        {
            return FindMatch(method, path);
        }
    }

    private StubResponse? FindMatch(string method, string path) =>
        _stubs.Values.FirstOrDefault(stub =>
            string.Equals(stub.Method, method, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(stub.Path, path, StringComparison.Ordinal));
}
