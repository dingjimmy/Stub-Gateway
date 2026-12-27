namespace StubGateway.Domain;

internal static class StubRequestValidator
{
    public static Dictionary<StubField, string[]> Validate(StubDefinition request)
    {
        var errors = new Dictionary<StubField, string[]>();
        if (string.IsNullOrEmpty(request.Method) || !request.Method.All(IsMethodCharacter))
        {
            errors[StubField.Method] = ["A valid HTTP method is required."];
        }

        if (string.IsNullOrEmpty(request.Path) || !request.Path.StartsWith('/') ||
            request.Path.Contains('?') || request.Path.Contains('#') ||
            request.Path.Any(char.IsControl))
        {
            errors[StubField.Path] = ["An absolute path without a query string or fragment is required."];
        }
        else if (request.Path.Equals("/health", StringComparison.OrdinalIgnoreCase) ||
                 request.Path.Equals("/status", StringComparison.OrdinalIgnoreCase) ||
                 request.Path.Equals("/__admin", StringComparison.OrdinalIgnoreCase) ||
                 request.Path.StartsWith("/__admin/", StringComparison.OrdinalIgnoreCase))
        {
            errors[StubField.Path] = ["The path is reserved for the service."];
        }

        if (request.Status is not (>= 200 and <= 599))
        {
            errors[StubField.Status] = ["A response status between 200 and 599 is required."];
        }
        else if (request.Status is 204 or 205 or 304 && !string.IsNullOrEmpty(request.Body))
        {
            errors[StubField.Body] = ["This response status does not permit a body."];
        }

        if (request.Body is null)
        {
            errors[StubField.Body] = ["A response body is required; use an empty string for no body."];
        }

        if (request.Query is not null &&
            request.Query.Any(parameter => string.IsNullOrEmpty(parameter.Key) || parameter.Value is null))
        {
            errors[StubField.Query] = ["Query parameters require a non-empty name and a value."];
        }

        if (request.Headers is not null &&
            request.Headers.Any(header => string.IsNullOrEmpty(header.Key) || header.Value is null))
        {
            errors[StubField.Headers] = ["Headers require a non-empty name and a value."];
        }

        if (request.ResponseHeaders is not null &&
            request.ResponseHeaders.Any(header => string.IsNullOrEmpty(header.Key) || header.Value is null))
        {
            errors[StubField.ResponseHeaders] = ["Response headers require a non-empty name and a value."];
        }

        return errors;
    }

    private static bool IsMethodCharacter(char character) =>
        char.IsAsciiLetterOrDigit(character) || "!#$%&'*+-.^_`|~".Contains(character);
}
