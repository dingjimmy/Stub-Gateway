# Project status — 2026-12-27

## Coverage

- All **9 capability areas** have specs and matching acceptance-test files.
- Of the **47 spec examples**, 40 have corresponding test cases. The seven query-specificity examples do not yet have tests.
- **12 tests** exercise real container/service behavior; **28 are skipped placeholders** marked "Not yet implemented".

| Capability | Tests | Active | Skipped |
|------------|------:|-------:|--------:|
| Distribution | 2 | 2 | 0 |
| Run the stub service | 4 | 4 | 0 |
| Define stubs | 13 | 6 | 7 |
| Path patterns | 3 | 0 | 3 |
| Realistic behaviour | 5 | 0 | 5 |
| Record traffic | 4 | 0 | 4 |
| Configuration | 4 | 0 | 4 |
| Management | 3 | 0 | 3 |
| CI and parallel runs | 2 | 0 | 2 |
| **Total** | **40** | **12** | **28** |

## Implementation

The project is at an early implementation stage. [The runtime](../src/StubGateway/Program.cs)
exposes `/health` and `/status`, plus an in-memory API for creating static stubs matched
by method, path, and optional required query parameters; unmatched requests return a
404 with a message. Six Define stubs scenarios are covered by real container
acceptance tests; the remaining scenarios are not yet verified. The
[container build](../src/StubGateway/Dockerfile) uses .NET 11 SDK and ASP.NET runtime
images. Recordings, configuration lifecycle, and workspaces are not implemented.
Both projects target `net11.0`.
Overlapping query matches currently use registration order; specificity-based
selection and ambiguity reporting are not implemented.
The acceptance-test project currently references coverlet.collector 10.1.1,
Microsoft.NET.Test.Sdk 18.13.0, Microsoft.Playwright 1.66.1, xunit 2.9.3, and
xunit.runner.visualstudio 4.0.2.

Active tests exercise the real container/service, but do not establish full capability
completion: for example, the startup test checks a hard-coded health response rather
than a configured stub response. Skipped tests contain scenario comments and no assertions.

## Latest validation

The full suite was run after adding ability to match stubs by query parameter:

```sh
dotnet test StubGateway.slnx --verbosity minimal
```

Results: **12 passed, 0 failed, 28 skipped**. The acceptance fixture builds the runtime
into a container image. The seven query-specificity examples do not yet have tests.

## Pick up next

Currently working on the **Define stubs** capability.

1. Select the next acceptance example placeholder test in the `DefineStubsTest.cs` file.
2. Replace the placeholder with actual test code
3. Confirm the test fails
4. Implement the behaviour specified in the example
5. Confirm the test passes.
