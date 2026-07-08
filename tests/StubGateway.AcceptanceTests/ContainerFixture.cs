using System.Diagnostics;
using System.Net;

namespace StubGateway.AcceptanceTests;

/// <summary>
/// Builds the StubGateway container image and manages container lifecycle for acceptance tests.
/// </summary>
public sealed class ContainerFixture : IAsyncLifetime
{
    private const int ContainerPort = 8080;
    private readonly string _repositoryRoot;
    private readonly string _projectRoot;
    private readonly string _imageTag;
    private string _runtime = string.Empty;

    public ContainerFixture()
    {
        _repositoryRoot = FindRepositoryRoot();
        _projectRoot = Path.Combine(_repositoryRoot, "src", "StubGateway");
        _imageTag = $"stub-gateway-acceptance-{Guid.NewGuid():N}";
    }

    public async Task InitializeAsync()
    {
        _runtime = await DetectRuntimeAsync();
        await RunOrThrowAsync(["build", "--target", "runtime", "-t", _imageTag, _projectRoot], _repositoryRoot);
    }

    public async Task DisposeAsync()
    {
        if (string.IsNullOrWhiteSpace(_runtime))
        {
            return;
        }

        await RunOrThrowAsync(["rmi", _imageTag], _repositoryRoot);
    }

    public async Task<RunningContainer> StartContainerAsync()
    {
        var hostPort = GetFreeTcpPort();
        var containerName = $"stub-gateway-dist-{Guid.NewGuid():N}";

        await RunOrThrowAsync(["run", "-d", "--name", containerName, "-p", $"{hostPort}:{ContainerPort}", _imageTag], _repositoryRoot);

        return new RunningContainer(this, containerName, new Uri($"http://127.0.0.1:{hostPort}/health"));
    }

    public async Task RemoveContainerAsync(string containerName)
    {
        await RunOrThrowAsync(["rm", "-f", containerName], _repositoryRoot);
    }

    public async Task<bool> WaitForContainerRunningAsync(string containerName, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;

        while (DateTime.UtcNow < deadline)
        {
            var runningResult = await RunOrThrowAsync(["inspect", "--format", "{{.State.Running}}", containerName], _repositoryRoot);
            if (string.Equals(runningResult.StdOut.Trim(), "true", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            await Task.Delay(250);
        }

        return false;
    }

    public async Task<(bool IsHealthy, string Body)> WaitForHealthResponseAsync(HttpClient httpClient, Uri healthUri, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        var body = string.Empty;
        Exception? lastTransportException = null;

        while (DateTime.UtcNow < deadline)
        {
            try
            {
                using var response = await httpClient.GetAsync(healthUri);
                body = await response.Content.ReadAsStringAsync();
                lastTransportException = null;

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return (true, body.Trim());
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
                $"Health endpoint {healthUri} was not reachable within {timeout.TotalSeconds:0}s. " +
                $"Last transport error: {lastTransportException.Message}");
        }

        return (false, body.Trim());
    }

    private async Task<CommandResult> RunOrThrowAsync(string[] arguments, string workingDirectory)
    {
        var result = await RunAsync(_runtime, arguments, workingDirectory);
        if (result.ExitCode != 0)
        {
            throw new Xunit.Sdk.XunitException(
                $"Command failed: {_runtime} {string.Join(' ', arguments)}{Environment.NewLine}" +
                $"Exit code: {result.ExitCode}{Environment.NewLine}" +
                $"STDOUT:{Environment.NewLine}{result.StdOut}{Environment.NewLine}" +
                $"STDERR:{Environment.NewLine}{result.StdErr}");
        }

        return result;
    }

    private static async Task<string> DetectRuntimeAsync()
    {
        foreach (var candidate in new[] { "podman", "docker" })
        {
            var version = await RunAsync(candidate, ["--version"], Environment.CurrentDirectory);
            if (version.ExitCode == 0)
            {
                return candidate;
            }
        }

        throw new Xunit.Sdk.XunitException("Podman or Docker is required to run distribution acceptance tests.");
    }

    private static async Task<CommandResult> RunAsync(string fileName, string[] arguments, string workingDirectory)
    {
        var processStartInfo = new ProcessStartInfo
        {
            FileName = fileName,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        foreach (var argument in arguments)
        {
            processStartInfo.ArgumentList.Add(argument);
        }

        using var process = new Process { StartInfo = processStartInfo };
        process.Start();

        var standardOutputTask = process.StandardOutput.ReadToEndAsync();
        var standardErrorTask = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        var standardOutput = await standardOutputTask;
        var standardError = await standardErrorTask;

        return new CommandResult(process.ExitCode, standardOutput, standardError);
    }

    private static int GetFreeTcpPort()
    {
        var listener = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "StubGateway.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new Xunit.Sdk.XunitException("Could not locate repository root containing StubGateway.slnx.");
    }

    /// <summary>
    /// Represents a started test container and ensures it is removed when disposed.
    /// </summary>
    public sealed class RunningContainer : IAsyncDisposable
    {
        private readonly ContainerFixture _fixture;
        private bool _disposed;

        internal RunningContainer(ContainerFixture fixture, string name, Uri healthUri)
        {
            _fixture = fixture;
            Name = name;
            HealthUri = healthUri;
        }

        public string Name { get; }

        public Uri HealthUri { get; }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            await _fixture.RemoveContainerAsync(Name);
        }
    }

    private sealed record CommandResult(int ExitCode, string StdOut, string StdErr);
}
