using StubGateway.Api;
using StubGateway.Domain;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:8080");
builder.Services.AddSingleton<IStubService, StubService>();

var app = builder.Build();

app.MapGet("/health", (HttpContext context, IStubService stubs) =>
    StubEndpoints.HandleHealthRequestAsync(context, stubs));
app.MapGet(
    "/status",
    () =>
    {
        // The service may listen on an internal port while being reached through a different
        // public-facing base URL, so allow that external URL to be provided explicitly.
        var baseUrl = Environment.GetEnvironmentVariable("STUB_BASE_URL") ?? "http://localhost:8080";
        return Results.Json(new { ready = true, baseUrl });
    });

app.MapStubEndpoints();

app.Run();
