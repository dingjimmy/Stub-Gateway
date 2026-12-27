namespace StubGateway.Domain;

/// <summary>
/// Represents the possible outcomes of creating a stub.
/// </summary>
public union StubCreationResult(StubCreated, StubExists, StubInvalid);

/// <summary>
/// A stub was created.
/// </summary>
public record StubCreated(Stub Stub);

/// <summary>
/// A stub already exists for the same method, path, and query criteria.
/// </summary>
public sealed record StubExists;

/// <summary>
/// The stub definition is invalid.
/// </summary>
public sealed record StubInvalid(IReadOnlyDictionary<StubField, string[]> Errors);