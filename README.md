# Stub Gateway

A lightweight HTTP test-double for acceptance tests. Replace third-party services with configurable stubs that return predetermined responses, without depending on real external systems.

This repository is **specification-first**: behaviour is defined in BDD form before implementation. High-level requirements are in [docs/requirements.md](docs/requirements.md). Canonical scenarios and rules are in [specs/](specs/).

## Repository layout

| Path | Purpose |
|------|---------|
| `docs/requirements.md` | High-level requirements, scope, and capability map |
| `specs/` | Gherkin spec files (`.spec`) with rules and executable scenarios |
| `src/StubGateway/Domain/` | Stub domain models, validation, and service |
| `src/StubGateway/Api/` | HTTP endpoints and API contracts |
| `src/StubGateway/` | Application startup and container build |

## Working with the spec

1. Read `docs/requirements.md` for scope and capability overview.
2. Implement against scenarios in `specs/`; keep step definitions thin and aligned with the spec language.
3. Add new behaviour by updating the relevant `.spec` file first, then adjust the requirements doc if scope changes.

## Status

The containerized service exposes `/health`, `/status`, and an initial in-memory stub API.
See [project status](docs/project-status.md) for implemented and pending scenarios.

Create a static stub while the service is running:

```sh
curl -i http://localhost:9090/__admin/stubs \
  -H 'Content-Type: application/json' \
  -d '{"method":"GET","path":"/payments/123","status":200,"body":"paid"}'
curl -i http://localhost:9090/payments/123
```

Registration returns `201 Created` with a `Location` for the stub, `400` for invalid
input, or `409` if the method and path are already configured. Stubs are held in memory
and lost on restart. `/health`, `/status`, and `/__admin` paths are reserved.
Unmatched requests return `404` with a message indicating that no stub matched.
Request matching by query, headers, body, and path patterns is not yet implemented.
