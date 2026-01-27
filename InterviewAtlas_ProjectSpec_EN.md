# InterviewAtlas — Project Spec (for GitHub Copilot)

This Markdown is designed to be pasted into GitHub Copilot (Chat / Workspace) as a **clear, step-by-step brief**.

---

## 1) Context & Problem

We are a consultancy company. When a new interview opportunity arrives for a client, it is difficult to:

- Find colleagues who previously worked for that **client**
- Understand which **team/position** they were in and what was asked
- Remember interview questions and feedback accurately
- Search and filter past experiences quickly (by client, team/position, role level, topics)

We want a single internal web app to **capture** and **search** interview experiences.

---

## 2) Product Goal

Employees can log in and:

1. Manage a directory of **Clients**
2. For each client, manage **Client Units** (one entity that represents both **Team** and **Position**)
3. Create **Interview Logs** for a selected client + unit
4. Search historical logs to prepare for upcoming interviews

---

## 3) Key Concept: Client Unit (Team + Position in one entity)

**Team** and **Position** are the **same entity** to keep the model simple and flexible.

Examples of a *Client Unit*:
- “Payments Tribe — Senior .NET Engineer”
- “Data Platform Squad — Staff Engineer”
- “Mobile Team — iOS Engineer”
- “Core Banking — Lead Engineer”

So the hierarchy is:

**Client → ClientUnit (Team/Position) → InterviewLog(s)**

---

## 4) MVP Scope

### 4.1 Must-have (MVP)
- Authentication (username/password)
- Client CRUD
- ClientUnit CRUD (under a client)
- Create Interview Log (with multiple questions)
- Search & filter interview logs
- Authorization rules (Member vs Admin)

### 4.2 Nice-to-have (Post-MVP)
- Tags management + autocomplete
- “Assignments”: who worked for which client/unit and when (Who can I ask?)
- Flag/moderation
- Export (PDF/CSV summaries)

---

## 5) Suggested Tech Stack (Simple and Fast)

- **.NET 8/9**
- **Web UI**: Blazor Web App (server-side + interactive where needed)
- **API**: ASP.NET Core Web API (separate project)
- **Auth**: ASP.NET Core Identity (cookie auth for Web; API protected via cookie/JWT as needed)
- **DB**: PostgreSQL (recommended) or SQL Server
- **ORM**: EF Core
- Optional: MediatR + FluentValidation (if you want CQRS)

> Goal: deliver a working MVP quickly with clean layering.

---

## 6) Solution Structure (Required)

Solution name: **InterviewAtlas**

Projects:

```
InterviewAtlas.sln
/src
  InterviewAtlas.Domain           # Entities, enums, business rules
  InterviewAtlas.Application      # Use cases (CQRS/services), DTOs, validation
  InterviewAtlas.Infrastructure   # EF Core DbContext, Identity, repositories, migrations
  InterviewAtlas.API              # REST endpoints for data access
  InterviewAtlas.Web              # Blazor UI (consumes API or uses Application directly)
```

### Architecture Notes
- **Domain**: pure, no EF Core references.
- **Application**: use cases; depends on Domain; defines interfaces like repositories.
- **Infrastructure**: implements Application interfaces; EF Core + Identity; depends on Application + Domain.
- **API**: thin controllers/minimal APIs; depends on Application (and DI uses Infrastructure).
- **Web (Blazor)**:
  - Either calls **API** via HttpClient (recommended for clearer separation)
  - Or directly calls Application (acceptable for internal tools, but less “API-first”)

For Copilot: prefer **Web → API** via HttpClient.

---

## 7) Core Domain Model (Minimum)

### 7.1 Client
- `Id (Guid)`
- `Name (string)` **unique**
- `Industry (string?)`
- `Description (string?)`
- Audit: `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`

### 7.2 ClientUnit (Team + Position)
Represents *both team and position* in one entity.

- `Id (Guid)`
- `ClientId (Guid)` FK
- `Name (string)` (e.g., “Payments Tribe — Senior .NET Engineer”)
- `UnitType (enum)` (optional): Team, Position, TeamPosition, Other
  - (You can also skip UnitType and rely on Name only for MVP)
- `Description (string?)`
- Audit fields

Constraints / indexes:
- Unique: `(ClientId, Name)`

### 7.3 InterviewLog
- `Id (Guid)`
- `ClientId (Guid)` FK
- `ClientUnitId (Guid?)` FK (nullable if unknown)
- `CreatedByUserId (string)` (Identity user id)
- `InterviewDate (DateOnly/DateTime)`
- `CandidateLevel (enum)` {Junior, Mid, Senior, Lead, Staff}
- `Outcome (enum)` {Unknown, Proceeded, Rejected, Offered}
- `ReactionNotes (string?)` (feedback/reaction from interviewer)
- `OverallNotes (string?)`
- `IsInterviewerAnonymous (bool)` default `true`
- Audit fields

Indexes:
- `(ClientId, ClientUnitId, InterviewDate)`
- Full-text/keyword search later if needed

### 7.4 InterviewQuestion
- `Id (Guid)`
- `InterviewLogId (Guid)` FK
- `QuestionText (string)`
- `Category (enum)` {SystemDesign, Coding, Behavioral, Cloud, Databases, DistributedSystems, Other}
- `Difficulty (enum?)` {Easy, Medium, Hard}
- `Notes (string?)`

Index:
- `(InterviewLogId)`

### 7.5 Tag (Optional)
- `Id (Guid)`
- `Name (string)` unique

Many-to-many:
- `InterviewQuestionTag (InterviewQuestionId, TagId)`

---

## 8) Pages (Blazor Web) — Build Order

### Phase 1 (MVP)
1. **Login**
2. **Dashboard**
   - Quick search input
   - Recently added logs
3. **Clients**
   - List + Create
4. **Client Detail**
   - ClientUnits list + Create ClientUnit
   - Recent interview logs
5. **Create Interview Log (Wizard)**
   - Step 1: Select Client + ClientUnit
   - Step 2: Interview date + Candidate level + Outcome
   - Step 3: Add questions (repeatable list)
   - Step 4: Reaction + Overall notes + Save
6. **Search**
   - Filters:
     - Client
     - ClientUnit
     - Category
     - Candidate level
     - Outcome
     - Date range
     - Keyword (question text + notes)
   - Results: paginated list
7. **Interview Log Detail**
   - View full log + questions
   - Edit/Delete (based on permissions)

### Phase 2 (Post-MVP)
- Tags management UI
- Assignments module
- Moderation/flagging UI
- Export UI

---

## 9) API Endpoints (REST)

Base routes (example):

### Clients
- `GET /api/clients`
- `POST /api/clients`
- `GET /api/clients/{id}`
- `PUT /api/clients/{id}`

### ClientUnits
- `GET /api/clients/{clientId}/units`
- `POST /api/clients/{clientId}/units`
- `PUT /api/units/{id}`
- `GET /api/units/{id}`

### Interview Logs
- `POST /api/interview-logs`
- `GET /api/interview-logs/{id}`
- `PUT /api/interview-logs/{id}`
- `DELETE /api/interview-logs/{id}`
- `GET /api/interview-logs/search?...` (paged + filters)

### Tags (optional)
- `GET /api/tags`
- `POST /api/tags`

---

## 10) Authorization Rules (MVP)

- **Member**
  - Create interview logs
  - Edit/Delete **own** logs
  - View/search all logs (internal tool)
  - Create clients/units (optional: either allow or restrict to Admin)

- **Admin**
  - Full access
  - Manage clients/units/tags
  - Edit/Delete any log
  - Manage users/roles (optional in MVP)

---

## 11) Acceptance Criteria (MVP Done)

1. Users can log in/out.
2. Users can create a Client and at least one ClientUnit.
3. Users can create an Interview Log with multiple questions.
4. Search supports filters (client, unit, category, date range, keyword) and returns results.
5. Client detail shows ClientUnits and latest logs.
6. Members can only edit/delete their own logs; Admin can manage all logs.

---

## 12) Step-by-step Implementation Plan (Copilot Task List)

### Step 1 — Bootstrap Solution
- Create projects with required references.
- Configure DI and configuration files.
- Set up PostgreSQL connection.
- Add EF Core migrations.
- Add Identity:
  - Seed roles: `Admin`, `Member`
  - Seed an initial admin user (dev only)

### Step 2 — Domain + Infrastructure
- Implement entities and enums in Domain.
- Implement DbContext and mappings in Infrastructure.
- Add constraints and indexes.
- Implement repositories (or use DbContext directly in Application for MVP).

### Step 3 — Application Layer Use Cases
- Create DTOs and request/response models.
- Implement use cases:
  - Clients CRUD
  - ClientUnits CRUD
  - InterviewLog create/update/delete/get
  - Search interview logs (paged)

### Step 4 — API Layer
- Implement controllers/minimal APIs.
- Add authentication & authorization.
- Add global exception handling and validation responses.

### Step 5 — Blazor Web
- Implement pages in the build order above.
- Use HttpClient typed client to call the API.
- Add basic UI components:
  - Client selector
  - ClientUnit selector
  - Question list editor (add/remove)
  - Search filters + results

### Step 6 — Polishing
- Audit fields auto-fill.
- Validation messages.
- Logging (Serilog).
- Basic responsive styling.

---

## 13) Privacy Guidelines
- Interviewer full name should be optional; allow anonymity by default.
- Avoid storing client confidential information; focus on questions/topics and general feedback.

---

## 14) Short Copilot Prompt (One Paragraph)

Build an internal system called InterviewAtlas with .NET (API + Blazor Web) using ASP.NET Core Identity, EF Core, and PostgreSQL. Model hierarchy: Client → ClientUnit (single entity representing both team and position) → InterviewLogs. Users can CRUD Clients and ClientUnits, create InterviewLogs with multiple Questions (category/difficulty), and search logs with filters (client, unit, category, candidate level, outcome, date range, keyword). Members can edit/delete only their own logs; Admin can manage everything. Include migrations, role seeding, and a dashboard + search UI.

