# Stub Gateway

A lightweight HTTP test-double for acceptance tests. Replace third-party services with configurable stubs that return predetermined responses, without depending on real external systems.

This repository is **specification-first**: behaviour is defined in BDD form before implementation. High-level requirements are in [docs/requirements.md](docs/requirements.md). Canonical rules and examples are in [specs/](specs/).

The `.spec` files are not executed directly. Handwritten xUnit acceptance tests provide executable examples against the container where implemented.

## Repository layout

| Path | Purpose |
|------|---------|
| `docs/requirements.md` | High-level requirements, scope, and capability map |
| `specs/` | BDD rules and examples (`.spec` files) |
| `src/StubGateway/Domain/` | Stub domain models, validation, and service |
| `src/StubGateway/Api/` | HTTP endpoints and API contracts |
| `src/StubGateway/` | Application startup and container build |
| `tests/StubGateway.AcceptanceTests/` | Container-based executable acceptance tests |

## Working with the spec

1. Read `docs/requirements.md` for scope and capability overview.
2. Implement against scenarios in `specs/`; keep acceptance tests aligned with the spec language.
3. Add new behaviour by updating the relevant `.spec` file first, then adjust the requirements doc if scope changes.

## Status

The containerized service exposes `/health`, `/status`, and an in-memory stub API.
See [project status](docs/project-status.md) for implemented and pending scenarios.

## Running the service

From the repository root, build and run the container with Docker:

```sh
docker build --target runtime -t stub-gateway src/StubGateway
docker run --rm -p 9090:8080 -e STUB_BASE_URL=http://localhost:9090 stub-gateway
```

Port `9090` on the host maps to port `8080` in the container. Podman can be used
instead of Docker.

Create a static stub while the service is running:

```sh
curl -i http://localhost:9090/__admin/stubs \
  -H 'Content-Type: application/json' \
  -d '{"method":"GET","path":"/payments/123","status":200,"body":"paid"}'
curl -i http://localhost:9090/payments/123
```

Registration returns `201 Created` with a `Location` for the stub, `400` for invalid
input, or `409` if a stub with the same method, path, query, header, and body-match
criteria is already configured.
Stubs are held in memory and lost on restart. `/health`, `/status`, and `/__admin` paths are reserved.
Unmatched requests return `404` with a message indicating that no stub matched.

To require query parameters, add a `query` object to the registration request, for
example `"query":{"q":"hello"}`. All configured parameters must match; additional
parameters are allowed. A repeated parameter matches if any value matches.
An empty `query` object is equivalent to omitting it.

To require request headers, add a `headers` object, for example
`"headers":{"X-Tenant":"north"}`. All configured headers must match; header names
are case-insensitive and values must match exactly. To match part of a request body,
set `bodyContains` to the required text fragment. When multiple stubs match a
request, the first registered match responds. Query-specificity selection and
ambiguity reporting are planned but not implemented. Path-pattern matching is not
yet implemented.

## Running tests

With the .NET 11 SDK and a running Docker or Podman runtime:

```sh
dotnet test StubGateway.slnx
```

The acceptance tests build and run the service container.
