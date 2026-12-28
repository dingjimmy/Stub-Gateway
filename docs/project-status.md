# Project status — 2026-12-28

## Coverage

- All **9 capability areas** have specs and matching acceptance-test files.
- Of the **51 spec examples**, 44 have corresponding acceptance-test cases. The seven query-specificity examples do not yet have tests.
- **23 tests** are active and **21 are skipped placeholders** marked "Not yet implemented".

| Capability | Tests | Active | Skipped |
|------------|------:|-------:|--------:|
| Distribution | 2 | 2 | 0 |
| Run the stub service | 4 | 4 | 0 |
| Define stubs | 17 | 17 | 0 |
| Path patterns | 3 | 0 | 3 |
| Realistic behaviour | 5 | 0 | 5 |
| Record traffic | 4 | 0 | 4 |
| Configuration | 4 | 0 | 4 |
| Management | 3 | 0 | 3 |
| CI and parallel runs | 2 | 0 | 2 |
| **Total** | **44** | **23** | **21** |

## Implementation

The [runtime](../src/StubGateway/Program.cs) exposes `/health`, `/status`, and an
in-memory stub API. Stubs can match method and path, optional query parameters,
headers, and body fragments; responses define status, headers, and body. Stubs can
also be updated or removed while the service stays up. `/health`, `/status`, and
`/__admin` paths are reserved, and unmatched requests return 404.

When multiple stubs match, the first registered match responds. Query-specificity
selection and ambiguity reporting are not implemented; the seven corresponding spec
examples do not yet have acceptance tests. Path patterns, realistic third-party
behaviour, traffic recording, configuration lifecycle, and isolated workspaces remain
pending. The broader Management scenarios are skipped, though the core stub
registration API is available. The [container build](../src/StubGateway/Dockerfile)
uses .NET 11 SDK and ASP.NET runtime images; both projects target `net11.0`.

## Latest validation

The acceptance test project was run on 2026-12-28:

```sh
dotnet test StubGateway.slnx
```

Results: **23 passed, 0 failed, 21 skipped**. The acceptance fixture builds and runs
the runtime container.

## Pick up next

Create a sample application that demonstrates configuring a stub and making a request to it through Stub Gateway.
