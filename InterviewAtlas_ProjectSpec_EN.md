# InterviewAtlas — Project Spec (Aligned with Current Code)

This document describes **what the current repository implements** (“as implemented”), and lists **optional future enhancements** separately.

---

## 1) Context & Goal

InterviewAtlas is an internal tool to capture and search interview experiences.

Primary goals:
- Keep a directory of **Clients**
- Define **Client Units** under each client (a simple representation of team/position)
- Create **Interview Logs** (with multiple questions)
- Search logs by filters (client/unit/category/level/outcome/date/keyword)

---

## 2) Solution Structure (As Implemented)

Solution: `InterviewAtlas.sln`

Projects:
- `InterviewAtlas.Domain` — entities + enums
- `InterviewAtlas.Application` — DTOs + service interfaces
- `InterviewAtlas.Infrastructure` — EF Core + Identity + service implementations
- `InterviewAtlas.API` — Minimal API endpoints + Identity API endpoints
- `InterviewAtlas.Web` — Blazor web app (exists in repo; spec below focuses on the API contracts)

---

## 3) Authentication & Authorization (As Implemented)

### 3.1 Auth mechanism
- The API uses **ASP.NET Core Identity** with **Identity API endpoints**:
  - Registered in `Program.cs` via:
    - `builder.Services.AddIdentityApiEndpoints<ApplicationUser>()`
    - `app.MapIdentityApi<ApplicationUser>()`
- Requests are authorized with standard `[Authorize]` / `[Authorize(Roles = "Admin")]` attributes on minimal endpoints.

### 3.2 Roles
- Roles used in code: `Admin`, `Member`.

### 3.3 Dev seeding (Development environment only)
When `ASPNETCORE_ENVIRONMENT=Development` (or `DOTNET_ENVIRONMENT=Development`), the API seeds:
- Roles: `Admin`, `Member`
- Users (defaults; configurable via appsettings):
  - Admin: `admin@local` / `Admin123$`
  - Member: `member@local` / `Member123$`

Config keys (API):
- `Seed:AdminEmail`, `Seed:AdminPassword`
- `Seed:MemberEmail`, `Seed:MemberPassword`

### 3.4 Authorization rules by feature
- **Clients**
  - Read: any authenticated user
  - Create/Update: **Admin** only
- **Client Units**
  - Read: any authenticated user
  - Create/Update: **Admin** only
- **Interview Logs**
  - Read/Search: any authenticated user
  - Create: any authenticated user
  - Update/Delete:
    - Admin can update/delete any log
    - Non-admin can update/delete **only logs they created**

Note: Update/Delete endpoints currently return `403 Forbid` when service returns `false` (which happens both for “not found” and “not allowed”).

---

## 4) Domain Model (As Implemented)

All entities inherit audit fields from `AuditableEntity`:
- `CreatedAt (DateTime)`
- `CreatedBy (string?)`
- `UpdatedAt (DateTime?)`
- `UpdatedBy (string?)`

### 4.1 Client
Entity: `InterviewAtlas.Domain.Entities.Client`
- `Id (Guid)`
- `Name (string)` **required & unique**
- `Industry (string?)`
- `Description (string?)`

Relationships:
- Client has many `ClientUnits` (cascade delete)
- Client has many `InterviewLogs` (cascade delete)

### 4.2 ClientUnit
Entity: `InterviewAtlas.Domain.Entities.ClientUnit`

Current representation is **two optional text fields**:
- `Id (Guid)`
- `ClientId (Guid)`
- `TeamName (string?)`
- `PositionName (string?)`

Constraints / indexes:
- Unique composite index: `(ClientId, TeamName, PositionName)`

Relationships:
- ClientUnit has many InterviewLogs, but delete is **restricted** if logs exist.

> Note: There is a `UnitType` enum in Domain, but it is not used by the current entity/DTOs/endpoints.

### 4.3 InterviewLog
Entity: `InterviewAtlas.Domain.Entities.InterviewLog`
- `Id (Guid)`
- `ClientId (Guid)`
- `ClientUnitId (Guid)` **required**
- `CreatedByUserId (string)` **required**
- `InterviewDate (DateOnly)` (stored as SQL `date`)
- `CandidateLevel (enum)`
- `Outcome (enum)`
- `ReactionNotes (string?)`
- `OverallNotes (string?)`
- `IsInterviewerAnonymous (bool)` default `true`

Indexes:
- `(ClientId, ClientUnitId, InterviewDate)`

### 4.4 InterviewQuestion
Entity: `InterviewAtlas.Domain.Entities.InterviewQuestion`
- `Id (Guid)`
- `InterviewLogId (Guid)`
- `QuestionText (string)` **required**
- `Category (enum)`
- `Difficulty (enum?)`
- `Notes (string?)`

Index:
- `(InterviewLogId)`

---

## 5) Enums (As Implemented)

### 5.1 CandidateLevel
`Junior, Mid, Senior, Lead, Staff`

### 5.2 InterviewOutcome
`Unknown(0), Proceeded, Rejected, Offered`

### 5.3 QuestionCategory
`SystemDesign, Coding, Behavioral, Cloud, Databases, DistributedSystems, Other`

### 5.4 QuestionDifficulty
`Easy, Medium, Hard`

---

## 6) Application Contracts (DTOs) (As Implemented)

### 6.1 Clients
- `ClientListItemDto (Id, Name, Industry, Description)`
- `ClientDetailDto (Id, Name, Industry, Description)`
- `CreateClientRequest (Name, Industry?, Description?)`
- `UpdateClientRequest (Name, Industry?, Description?)`

### 6.2 Client Units
- `ClientUnitListItemDto (Id, ClientId, TeamName?, PositionName?)`
- `CreateClientUnitRequest (TeamName?, PositionName?)`
- `UpdateClientUnitRequest (TeamName?, PositionName?)`

### 6.3 Interview Logs
- `InterviewQuestionDto (Id, QuestionText, Category, Difficulty?, Notes?)`
- `InterviewLogDetailDto (Id, ClientId, ClientUnitId, CreatedByUserId, InterviewDate, CandidateLevel, Outcome, ReactionNotes?, OverallNotes?, IsInterviewerAnonymous, Questions[])`

Create/Update requests:
- `CreateInterviewQuestionRequest (Id?, QuestionText, Category, Difficulty?, Notes?)`
- `CreateInterviewLogRequest (ClientId, ClientUnitId, InterviewDate, CandidateLevel, Outcome, ReactionNotes?, OverallNotes?, IsInterviewerAnonymous, Questions[])`
- `UpdateInterviewLogRequest` has the same shape as create.

Search:
- `InterviewLogSearchRequest`
  - Filters: `ClientId?`, `ClientUnitId?`, `Category?`, `CandidateLevel?`, `Outcome?`, `From?`, `To?`, `Keyword?`
  - Paging: `Page` (default 1), `PageSize` (default 20)
- `InterviewLogSearchItemDto (Id, ClientId, ClientUnitId, InterviewDate, CandidateLevel, Outcome, Snippet?)`
- `PagedResult<T> (Items, TotalCount, Page, PageSize)`

Paging behavior:
- `Page < 1` becomes `1`
- `PageSize <= 0` or `PageSize > 200` becomes `20`

---

## 7) API Endpoints (As Implemented)

Base: API endpoints are under `/api/*`. Authentication endpoints are provided by `MapIdentityApi`.

### 7.1 Clients
Group: `/api/clients`

- `GET /api/clients/`
  - Auth: `[Authorize]`
  - Response: `200 OK` with `ClientListItemDto[]`

- `GET /api/clients/{id:guid}`
  - Auth: `[Authorize]`
  - Response:
    - `200 OK` with `ClientDetailDto`
    - `404 Not Found`

- `POST /api/clients/`
  - Auth: `[Authorize(Roles = "Admin")]`
  - Body: `CreateClientRequest`
  - Response: `201 Created` with `{ id }`

- `PUT /api/clients/{id:guid}`
  - Auth: `[Authorize(Roles = "Admin")]`
  - Body: `UpdateClientRequest`
  - Response:
    - `204 No Content`
    - `404 Not Found`

### 7.2 Client Units
- `GET /api/clients/{clientId:guid}/units`
  - Auth: `[Authorize]`
  - Response: `200 OK` with `ClientUnitListItemDto[]`

- `POST /api/clients/{clientId:guid}/units`
  - Auth: `[Authorize(Roles = "Admin")]`
  - Body: `CreateClientUnitRequest`
  - Response: `201 Created` with `{ id }` and location `/api/units/{id}`

- `GET /api/units/{id:guid}`
  - Auth: `[Authorize]`
  - Response:
    - `200 OK` with `ClientUnitListItemDto`
    - `404 Not Found`

- `PUT /api/units/{id:guid}`
  - Auth: `[Authorize(Roles = "Admin")]`
  - Body: `UpdateClientUnitRequest`
  - Response:
    - `204 No Content`
    - `404 Not Found`

### 7.3 Interview Logs
- `POST /api/interview-logs`
  - Auth: `[Authorize]`
  - Body: `CreateInterviewLogRequest`
  - Response:
    - `201 Created` with `{ id }`
    - `401 Unauthorized` (if user id claim is missing)

- `GET /api/interview-logs/{id:guid}`
  - Auth: `[Authorize]`
  - Response:
    - `200 OK` with `InterviewLogDetailDto`
    - `404 Not Found`

- `PUT /api/interview-logs/{id:guid}`
  - Auth: `[Authorize]`
  - Body: `UpdateInterviewLogRequest`
  - Response:
    - `204 No Content` (success)
    - `401 Unauthorized` (if user id claim is missing)
    - `403 Forbid` (not owner, not admin, OR log not found)

- `DELETE /api/interview-logs/{id:guid}`
  - Auth: `[Authorize]`
  - Response:
    - `204 No Content` (success)
    - `401 Unauthorized` (if user id claim is missing)
    - `403 Forbid` (not owner, not admin, OR log not found)

- `GET /api/interview-logs/search?...`
  - Auth: `[Authorize]`
  - Query (from `InterviewLogSearchRequest`):
    - `ClientId`, `ClientUnitId`, `Category`, `CandidateLevel`, `Outcome`, `From`, `To`, `Keyword`, `Page`, `PageSize`
  - Response: `200 OK` with `PagedResult<InterviewLogSearchItemDto>`

Search semantics:
- `Category`: returns logs where **any question** has that category.
- `Keyword`: case-insensitive substring search (PostgreSQL `ILIKE`) across:
  - `ReactionNotes`, `OverallNotes`, `QuestionText`, `Question Notes`

---

## 8) Error Handling (As Implemented)

Global exception middleware is registered via `app.UseApiExceptionHandling()`.

Behavior:
- `DbUpdateException` → `409 Conflict` with `application/problem+json`
- `InvalidOperationException` → `400 Bad Request` with `application/problem+json`
- Any other exception → `500 Internal Server Error` with `application/problem+json`

Endpoints otherwise return explicit results (`404`, `401`, `403`, etc.) as described above.

---

## 9) Data & Persistence (As Implemented)

- EF Core DbContext: `AppDbContext` (inherits from `IdentityDbContext<ApplicationUser>`)
- Provider: **Npgsql / PostgreSQL**
- Connection string key: `ConnectionStrings:Default`
- Migration apply on startup: `ApplyMigrationsAsync()` is called in API startup.

Delete behaviors:
- Client → Units: Cascade
- Client → Logs: Cascade
- ClientUnit → Logs: Restrict (cannot delete a unit if logs exist)
- InterviewLog → Questions: Cascade

---

## 10) Known Gaps / Differences vs Original “Wishlist” Spec

These items are **not implemented** in the current code and should be treated as future work:
- Tags (Tag entity + many-to-many on questions + endpoints/UI)
- Assignments module (“who worked where and when”)
- Moderation/flagging
- Export (PDF/CSV)
- Full-text indexing/search (beyond current ILIKE)

Also note current behavior details:
- `ClientUnit` is represented as `(TeamName?, PositionName?)`, not a single `Name`.
- `InterviewLog.ClientUnitId` is required (not nullable).
- Interview log update currently:
  - Updates existing questions when `Id` is provided
  - Adds new questions when `Id` is null
  - Does **not** remove questions that are omitted from the update request

---

## 11) Acceptance Criteria (Current MVP)

1. In Development, the API seeds `Admin`/`Member` users; authentication uses Identity endpoints.
2. Authenticated users can list and view clients.
3. Admin users can create/update clients.
4. Authenticated users can list/view client units.
5. Admin users can create/update client units.
6. Authenticated users can create interview logs with questions.
7. Authenticated users can search interview logs with paging and filters.
8. Users can update/delete their own logs; Admin can update/delete any log.

---

## 12) Future Enhancements (Optional)

If you want to extend beyond the current codebase:
- Add `ClientUnit.DisplayName` (computed) or migrate to a single `Name` field.
- Add Tags (entity + autocomplete) and tag filtering.
- Improve update semantics for questions (support delete/replace).
- Return `404 Not Found` for missing logs on update/delete (instead of current `403`).
- Add UI pages described in the original spec (Dashboard, Client Detail, Wizard create flow, etc.).
