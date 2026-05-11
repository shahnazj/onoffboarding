# On / Off Ops — OnOffboarding solution (README)

Internal app for **employee onboarding** and **offboarding**: managers and admins run cases and IT access checklists; employees see **their** cases and **My services** (granted resources). Authentication and roles come from **Microsoft Entra ID** (Azure AD).

This file is the **project README** for the `OnOffboardingApp` solution.

---

## Requirements

| Requirement            | Notes                                                                             |
| ---------------------- | --------------------------------------------------------------------------------- |
| **.NET SDK**           | 9.x (solution targets `net9.0`)                                                   |
| **SQL Server**         | Azure SQL or local SQL Server for EF Core                                         |
| **Microsoft Entra ID** | Two app registrations (SPA + API), app roles, API scope — see `ENTRA-ID-SETUP.md` |

---

## Solution layout

| Project                             | Folder                                | Role                                                                                                                                             |
| ----------------------------------- | ------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------ |
| **OnOffboardingApp.Client**         | `src/OnOffboardingApp.Client`         | **Blazor WebAssembly** UI (MudBlazor, MSAL). Calls the API with bearer tokens.                                                                   |
| **OnOffboardingApi.API**            | `src/OnOffboardingApp.API`            | **ASP.NET Core Web API** — controllers, JWT auth, CORS, middleware, AutoMapper.                                                                  |
| **OnOffboardingApi.Core**           | `src/OnOffboardingApp.Core`           | **Domain + use cases** — entities, services, validators, repository/service interfaces. References **Shared** only.                              |
| **OnOffboardingApi.Infrastructure** | `src/OnOffboardingApp.Infrastructure` | **EF Core** — `ApplicationDbContext`, configurations, repositories, migrations, seed.                                                            |
| **OnOffboardingApi.Shared**         | `src/OnOffboardingApp.Shared`         | **DTOs + API enums** — request/response models and shared enums (`CaseType`, `CaseStatus`, etc.). No reference to other app projects.            |
| **OnOffboardingApp.Core.Tests**     | `src/OnOffboardingApp.Core/tests`     | **xUnit** tests for core services (in-memory fakes). Excluded from the Core compile via `DefaultItemExcludes` in `OnOffboardingApi.Core.csproj`. |

Solution file: `OnOffboardingApp.sln`

---

## OnOffboardingApi.API

HTTP entry point for the backend.

**Contains:** `Controllers/`, `Middleware/` (exception handling, Entra user provisioning), `Mappings/` (AutoMapper), `Authorization/` (role helpers, case ownership), `Program.cs`, `appsettings*.json`.

**Does not use** separate `DTOs/` or `Filters/` folders — DTOs live in **Shared**; cross-cutting logic is in middleware and authorization classes.

**Responsibilities:** JWT validation (Microsoft.Identity.Web), policies (`Employee`, `Manager`, `Admin`, combinations), OpenAPI in Development, applies EF migrations on startup (`Database.Migrate()`).

---

## OnOffboardingApi.Core

Business rules and domain model. **References only** `OnOffboardingApi.Shared` (for enums/DTOs where needed at boundaries).

**Contains:** `Domain/Entities/`, `Services/`, `Interfaces/`, `Validators/`, `Exceptions/`.

**Note:** Domain **enums** used across API and client (e.g. `CaseType`, `CaseResourceStatus`) live in **Shared** (`Shared/Enums/`), not under `Core/Domain`.

**Tests:** `tests/*.cs` + `OnOffboardingApp.Core.Tests.csproj` — run with `dotnet test` (see below).

---

## OnOffboardingApi.Infrastructure

EF Core SQL Server persistence.

**Contains:** `Data/` (`ApplicationDbContext`, `Configurations/`, `Seed/`), `Repositories/`, `Migrations/`, `Extensions/` (DI registration).

---

## OnOffboardingApi.Shared

Contracts shared by API, Core, Infrastructure, and Client.

**Contains:** `DTOs/Requests/`, `DTOs/Responses/`, `Enums/`.

---

## OnOffboardingApp.Client

**Blazor WebAssembly** SPA (standalone WASM, not hosted inside the API project).

**Contains:** `Pages/` (Home, Cases, Case create/edit/detail, Users, User edit, Resources, Work queue, auth pages), `Layout/`, `Services/` (`OnboardingApiClient`, MSAL handlers), `Components/`, `wwwroot/` (including `appsettings.json` / `Development` / `Production` for `ApiBaseUrl` and `AzureAd`).

**UX:** Employee-only users see **My services** in the nav and on the catalog page; managers/admins see **Resources** where applicable.

---

## Architecture (data flow)

```
┌──────────────────────────────────────┐
│  OnOffboardingApp.Client (Blazor WASM) │
└──────────────────────────────────────┘
              │ HTTPS + JWT
              ▼
┌──────────────────────────────────────┐
│  OnOffboardingApi.API (Web API)       │
└──────────────────────────────────────┘
              │
              ▼
┌──────────────────────────────────────┐
│  OnOffboardingApi.Core (services)    │
└──────────────────────────────────────┘
              │
              ▼
┌──────────────────────────────────────┐
│  OnOffboardingApi.Infrastructure     │
└──────────────────────────────────────┘
              │
              ▼
        ┌─────────────┐
        │ SQL Server  │
        └─────────────┘

OnOffboardingApi.Shared ◄── referenced by API, Core, Infrastructure, Client
```

---

## Run locally

1. **SQL:** Set connection string `ConnectionStrings:DefaultConnection` (API `appsettings.Development.json` or [User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)).

2. **Entra:** Configure API + SPA as in `ENTRA-ID-SETUP.md`. Align client `wwwroot/appsettings.Development.json` with your SPA app registration.

3. **API** (from repo root `OnOffboardingApp`):

   ```bash
   dotnet run --project src/OnOffboardingApp.API/OnOffboardingApi.API.csproj
   ```

4. **Client** (second terminal):

   ```bash
   dotnet run --project src/OnOffboardingApp.Client/OnOffboardingApp.Client.csproj
   ```

   Open the HTTPS URL printed by the client (dev host). The client should point `ApiBaseUrl` at your running API (e.g. `https://localhost:7020` if that matches your API launch profile).

---

## Database

Apply schema from the API project directory:

```bash
dotnet ef database update --project src/OnOffboardingApp.Infrastructure/OnOffboardingApi.Infrastructure.csproj --startup-project src/OnOffboardingApp.API/OnOffboardingApi.API.csproj
```

The API also runs **`Migrate()`** on startup, so a reachable DB with valid credentials is enough for dev after the first run.

---

## Tests

```bash
dotnet test src/OnOffboardingApp.Core/tests/OnOffboardingApp.Core.Tests.csproj
```

Core service tests use lightweight in-memory repository fakes (no real database).

---

## Deploy (Azure)

- **Blazor WASM on Azure App Service:** Prefer a **Windows** Web App for the client so IIS can use the published **`web.config`** (see `DEPLOY-CLIENT-WINDOWS-AZURE.md`). Linux + .NET stack alone is a poor fit for standalone WASM static output.

- **API:** Publish and deploy separately; set **Application settings** for connection string and `AzureAd:*`.

---

## Related documentation

| File                             | Purpose                                               |
| -------------------------------- | ----------------------------------------------------- |
| `ENTRA-ID-SETUP.md`              | Entra app registrations, roles, scopes, redirect URIs |
| `DEPLOY-CLIENT-WINDOWS-AZURE.md` | Windows App Service zip deploy for the Blazor client  |

## Quick reference

| Project        | Type                 | Purpose                                             |
| -------------- | -------------------- | --------------------------------------------------- |
| Client         | Blazor WebAssembly   | UI, MSAL, MudBlazor                                 |
| API            | ASP.NET Core Web API | REST, auth, middleware                              |
| Core           | Class Library        | Domain + business services + tests (nested project) |
| Infrastructure | Class Library        | EF Core, SQL, repositories                          |
| Shared         | Class Library        | DTOs + shared enums                                 |
