### ProductApi — Simple Products Web API with a tiny frontend

This repository contains a small, production‑friendly starting point for a Products service. It’s an ASP.NET Core Web API (targeting .NET 10) backed by Entity Framework Core with SQLite. You get a minimal HTML/JS page for basic CRUD, clean separation of responsibilities, and sensible defaults for validation, error handling, and logging context.

Why this exists: to demonstrate a clear, extensible API that could later evolve and integrate with other services while keeping the entry experience simple.

Highlights at a glance
- Code‑First EF Core with migrations and a unique index on Sku for strong data integrity.
- MediatR (light CQRS): thin controllers; handlers encapsulate business logic.
- Validation via FluentValidation in the MediatR pipeline; consistent ProblemDetails responses.
- Centralized error handling middleware; correlation ID middleware for request tracing.
- List endpoint supports pagination and sorting out of the box.
- Simple frontend (wwwroot) served by the same application.
- Ready-to-run Dockerfile and docker-compose for local use; GitHub Actions CI builds and tests on every push/PR.

How to run
1) From the repo root:
   - dotnet restore
   - dotnet build
2) Start the API:
   - dotnet run --project ProductApi/ProductApi.csproj
3) After startup, check the console for the port, then open:
   - Frontend: http://localhost:5xxx/
   - API root: http://localhost:5xxx/api/products
   - Swagger (Development only): http://localhost:5xxx/swagger

Run with Docker (optional)
- Build and start with Compose from repo root:
  - docker compose up --build
- The app will listen on http://localhost:8080 (mapped from container). Default env in compose:
  - ASPNETCORE_URLS=http://+:8080
  - DISABLE_HTTPS_REDIRECT=true (HTTP only in container)
  - SEED_DATA=true (adds a few sample products on first run)
  - ConnectionStrings__DefaultConnection=Data Source=/data/app.db (persisted on a named volume)
- Stop and remove containers/volume:
  - docker compose down -v

Notes
- The app uses a local SQLite file database and applies migrations automatically on startup.
- HTTPS may be enabled by your profile; both HTTP and HTTPS URLs will work.

Architecture and key design decisions
- Persistence: EF Core (Code‑First + migrations). The Product entity defines a unique index on Sku to prevent duplicates even under concurrency.
- Application layer: MediatR command/query handlers keep controllers slim and make logic testable.
- Validation: FluentValidation runs in a MediatR pipeline behavior. SKU uniqueness is validated asynchronously against the database. Validation failures return HTTP 400 as RFC7807 ProblemDetails (application/problem+json).
- Error handling: A single ErrorHandlingMiddleware converts validation errors to ProblemDetails (400) and unexpected exceptions to ProblemDetails (500).
- Observability: CorrelationIdMiddleware accepts or generates X‑Correlation‑Id, propagates it in responses, and scopes logs to the same id.
- DevOps: Dockerfile supports multi-stage build; compose.yaml sets sane defaults for local runs, persistent SQLite volume, optional seed data; CI via GitHub Actions restores, builds, and runs tests.

Data model
- Product
  - Id (int)
  - Name (required, max 200)
  - Sku (required, max 64, unique)
  - Price (decimal, 18,2)
  - IsActive (bool)
  - CreatedAt (UTC)

API overview
- GET /api/products?onlyActive=true&page=1&pageSize=100&sortBy=createdAt|name|sku|price&sortDir=asc|desc
- GET /api/products/{id}
- POST /api/products — body: { name, sku, price } → 201 Created
- PUT /api/products/{id} — body: { name, sku, price } → 204 No Content
- POST /api/products/{id}/deactivate → 204 No Content

Validation and errors
- FluentValidation checks request shape and business rules like SKU uniqueness.
- On failure, the response is ProblemDetails (400) with an errors dictionary keyed by field name.
- Unhandled exceptions are returned as ProblemDetails (500). All ProblemDetails include a traceId for easier correlation.

Frontend
Open the root URL (/) to use a minimal interface that lists products (with an “only active” toggle), lets you add items, update fields, and deactivate records. It talks directly to the API endpoints above.

Project map (where to look)
- src/ProductApi.Api/Controllers — API controllers (thin)
- src/ProductApi.Api/Middleware — ErrorHandling and Correlation ID middleware
- src/ProductApi.Application — MediatR handlers, validators, and pipeline behaviors
- src/ProductApi.Persistence — DbContext, entities, and migrations (SQLite)
- src/ProductApi.Contracts — request/response contracts
- src/ProductApi.Api/wwwroot — static frontend assets
- ci.yml — GitHub Actions pipeline (restore, build, test) – just an example, not tested
- compose.yaml — docker-compose for local run (port 8080, seed data, persistent DB)

Tests
Unit and small integration‑style tests cover validators, handlers, middleware, and SQLite in‑memory scenarios. Run them with:
- dotnet test

What could be improved next
- Placeholders: there are some placeholder classes/interfaces for future use. Search for "// Placeholder".
- API: total count and basic search in list responses; optional API versioning; richer Swagger metadata.
- Observability: enable OpenTelemetry (traces/metrics) with exporters; structured logging enrichment.
- Data: optimistic concurrency (rowversion/ETag) and basic auditing for changes.
- Frontend: client‑side pagination/sorting and small UX improvements.
- Testing: broader integration tests (e.g., Testcontainers) and E2E flows.
- DevOps: push images to a registry from CI; add multi-arch images; production Dockerfile hardening; healthchecks; environment-specific compose profiles.
- The Sku uniqueness validation is concerning. It might need to be improved if it becomes a bottleneck in production.