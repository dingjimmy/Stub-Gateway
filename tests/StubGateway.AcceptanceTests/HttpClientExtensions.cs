using System.Net;

namespace StubGateway.AcceptanceTests;

public static class HttpClientExtensions
{
    public static async Task<string> WaitForOkResponseBodyAsync(this HttpClient httpClient, Uri requestUri, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        Exception? lastTransportException = null;

        while (DateTime.UtcNow < deadline)
        {
            try
            {
                using var response = await httpClient.GetAsync(requestUri);
                var body = await response.Content.ReadAsStringAsync();
                lastTransportException = null;

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return body.Trim();
                }
            }
            catch (HttpRequestException exception)
            {
                lastTransportException = exception;
            }
            catch (TaskCanceledException exception)
            {
                lastTransportException = exception;
            }

            await Task.Delay(250);
        }

        if (lastTransportException is not null)
        {
            throw new Xunit.Sdk.XunitException(
                $"Request to {requestUri} was not reachable within {timeout.TotalSeconds:0}s. " +
                $"Last transport error: {lastTransportException.Message}");
        }

        throw new Xunit.Sdk.XunitException(
            $"Request to {requestUri} did not return 200 OK within {timeout.TotalSeconds:0}s.");
    }
}
