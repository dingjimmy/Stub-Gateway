# Project status — 2026-12-23

## Coverage

- All **9 capability areas** have specs and matching acceptance-test files.
- The **38 spec examples** have corresponding test cases.
- **7 tests** exercise real container/service behavior; **31 are skipped placeholders** marked "Not yet implemented".

| Capability | Tests | Active | Skipped |
|------------|------:|-------:|--------:|
| Distribution | 2 | 2 | 0 |
| Run the stub service | 4 | 4 | 0 |
| Define stubs | 11 | 1 | 10 |
| Path patterns | 3 | 0 | 3 |
| Realistic behaviour | 5 | 0 | 5 |
| Record traffic | 4 | 0 | 4 |
| Configuration | 4 | 0 | 4 |
| Management | 3 | 0 | 3 |
| CI and parallel runs | 2 | 0 | 2 |
| **Total** | **38** | **7** | **31** |

## Implementation

The project is at an early implementation stage. [The runtime](../src/StubGateway/Program.cs)
exposes `/health` and `/status`, plus an in-memory API for creating static stubs matched
by method and path. One matching scenario is covered by a real container acceptance test;
the remaining Define stubs scenarios are not yet verified. The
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

The first method/path acceptance example failed because stub registration returned `404`,
then passed after implementation. The example and four run-service regression tests passed:

```sh
dotnet test tests/StubGateway.AcceptanceTests/StubGateway.AcceptanceTests.csproj --filter 'FullyQualifiedName~StubGateway.AcceptanceTests.RunStubService|FullyQualifiedName=StubGateway.AcceptanceTests.DefineStubs.AStubIsIdentifiedByHowIncomingRequestsAreMatched.MatchByHttpMethodAndPath' --verbosity minimal
dotnet build StubGateway.slnx --verbosity minimal
dotnet build src/StubGateway/StubGateway.csproj --verbosity minimal
dotnet test tests/StubGateway.AcceptanceTests/StubGateway.AcceptanceTests.csproj --verbosity minimal
```

Results: **5 passed, 0 failed** in the filtered test run; the full suite reported
**7 passed, 0 failed, 31 skipped**. Both builds succeeded with **0 warnings and 0 errors**.
The solution currently includes the acceptance-test project only; the acceptance
fixture builds the runtime into the container image.

The previous `sg docker` workaround is no longer needed in this session.

## Pick up next

1. Review the first stub-definition acceptance example before proceeding.
2. Work through the distinct-methods and unmatched-request examples one at a time.
3. Replace other skipped placeholders as the remaining capabilities are implemented.
