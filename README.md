# Parts Request Portal

A workshop parts-request and approval app: **Angular 18 + ASP.NET Core 8 Web API + SQL Server (EF Core)**.

Technicians raise a request for a part against a vehicle (VIN). The API checks stock, and a manager moves it through the approval workflow:

```
Pending ──► Approved ──► Fulfilled   (fulfilling deducts stock)
   └──────► Rejected
```

It's modelled on the kind of automotive parts-request workflow I've worked on professionally, rebuilt from scratch on a current stack.

## Stack

| Layer | Tech |
|---|---|
| Frontend | Angular 18 (standalone components, new `@if`/`@for` control flow, lazy routes), NgRx Store + Effects, Reactive Forms, responsive SCSS |
| Tests (UI) | Jasmine + Karma (reducer, form validation, workflow rules) |
| API | ASP.NET Core 8 Web API, async/await throughout, ProblemDetails errors, Swagger, health checks |
| Data | EF Core 8 on SQL Server, rowversion for optimistic concurrency, index on `(Status, UpdatedAtUtc)` |
| Tests (API) | xUnit, EF Core InMemory, `FakeTimeProvider` for deterministic timestamps |
| CI | Azure Pipelines (`azure-pipelines.yml`) and GitHub Actions |

## Design notes

- **Workflow rules live in the domain** (`ApprovalWorkflow`), not the controller. An invalid move returns **409 Conflict** with a ProblemDetails body. The Angular client mirrors the same rules so it only shows valid buttons.
- **Optimistic concurrency**: two managers approving the same request can't silently overwrite each other (rowversion).
- **Time is injected** (`TimeProvider`) so tests don't depend on the clock.
- **VIN validation** follows ISO 3779 (17 chars, no I/O/Q) on both client and server.

## Run it

```bash
docker compose up -d                 # SQL Server 2022
cd server && dotnet run --project PartsRequest.Api   # http://localhost:5080/swagger
cd client && npm install && npx ng serve  # http://localhost:4200
```

Tests:

```bash
dotnet test server/PartsRequestPortal.sln
cd client && npx ng test --watch=false
```

## How this was built

Built as a portfolio project with AI pair-programming (Claude), the same way I use GitHub Copilot and Claude day to day. I reviewed and can explain the design choices above.
