using Xunit.Abstractions;
using Xunit.Sdk;

namespace StubGateway.AcceptanceTests;

[TraitDiscoverer("StubGateway.AcceptanceTests.FeatureDiscoverer", "StubGateway.AcceptanceTests")]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class FeatureAttribute(string name) : Attribute, ITraitAttribute
{
    public string Name { get; } = name;
}

[TraitDiscoverer("StubGateway.AcceptanceTests.RuleDiscoverer", "StubGateway.AcceptanceTests")]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class RuleAttribute(string name) : Attribute, ITraitAttribute
{
    public string Name { get; } = name;
}

public class FeatureDiscoverer : ITraitDiscoverer
{
    public IEnumerable<KeyValuePair<string, string>> GetTraits(IAttributeInfo traitAttribute)
    {
        yield return new KeyValuePair<string, string>("Feature", traitAttribute.GetNamedArgument<string>("Name"));
    }
}

public class RuleDiscoverer : ITraitDiscoverer
{
    public IEnumerable<KeyValuePair<string, string>> GetTraits(IAttributeInfo traitAttribute)
    {
        yield return new KeyValuePair<string, string>("Rule", traitAttribute.GetNamedArgument<string>("Name"));
    }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ExampleAttribute : FactAttribute
{
    public ExampleAttribute(string displayName, string? skip = null)
    {
        DisplayName = displayName;
        Skip = skip;
    }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ExamplesAttribute : TheoryAttribute
{
    public ExamplesAttribute(string displayName) => DisplayName = displayName;
}


