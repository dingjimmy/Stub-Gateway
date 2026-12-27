# Project status — 2026-12-27

## Coverage

- All **9 capability areas** have specs and matching acceptance-test files.
- The **38 spec examples** have corresponding test cases.
- **9 spec examples** exercise real container/service behavior; **29 are skipped placeholders** marked "Not yet implemented".

| Capability | Tests | Active | Skipped |
|------------|------:|-------:|--------:|
| Distribution | 2 | 2 | 0 |
| Run the stub service | 4 | 4 | 0 |
| Define stubs | 11 | 3 | 8 |
| Path patterns | 3 | 0 | 3 |
| Realistic behaviour | 5 | 0 | 5 |
| Record traffic | 4 | 0 | 4 |
| Configuration | 4 | 0 | 4 |
| Management | 3 | 0 | 3 |
| CI and parallel runs | 2 | 0 | 2 |
| **Total** | **38** | **9** | **29** |

## Implementation

The project is at an early implementation stage. [The runtime](../src/StubGateway/Program.cs)
exposes `/health` and `/status`, plus an in-memory API for creating static stubs matched
by method and path; unmatched requests return a 404 with a message. Three Define stubs
scenarios are covered by real container acceptance tests; the remaining scenarios are
not yet verified. The
[container build](../src/StubGateway/Dockerfile) uses .NET 11 SDK and ASP.NET runtime
images. Recordings, configuration lifecycle, and workspaces are not implemented.
Both projects target `net11.0`.
The acceptance-test project currently references coverlet.collector 10.1.1,
Microsoft.NET.Test.Sdk 18.13.0, Microsoft.Playwright 1.66.1, xunit 2.9.3, and
xunit.runner.visualstudio 4.0.2.

Active tests exercise the real container/service, but do not establish full capability
completion: for example, the startup test checks a hard-coded health response rather
than a configured stub response. Skipped tests contain scenario comments and no assertions.

## Latest validation

The unmatched-request acceptance example first failed because the 404 response body
was empty, then passed after adding a message. The solution and full acceptance suite
were run:

```sh
dotnet build StubGateway.slnx --verbosity minimal
dotnet test tests/StubGateway.AcceptanceTests/StubGateway.AcceptanceTests.csproj --verbosity minimal
```

Results: build succeeded with **0 warnings and 0 errors**; acceptance tests reported
**9 passed, 0 failed, 29 skipped**. The acceptance fixture builds the runtime into a
container image.

The previous `sg docker` workaround is no longer needed in this session.

## Pick up next

1. Select the next skipped acceptance example.
2. Implement the remaining capabilities one example at a time.
