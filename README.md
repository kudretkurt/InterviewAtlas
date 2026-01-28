# InterviewAtlas (POC)

InterviewAtlas is a small **proof-of-concept** (.NET + PostgreSQL) for capturing and searching interview experiences inside a company.

> Important note
>
> - This repository is a **POC / MVP** and contains only the core features.
> - Some parts of the codebase were **AI-assisted** (generated/refactored with help of AI tools).
> - It is **not guaranteed to be bug-free** and it is **not production-hardened**.
> - If we build a real product, we will very likely **re-design and re-implement** significant parts of this solution (architecture, auth, validation, testing, UI/UX, etc.).

---

## What’s inside

Core features implemented:
- Authentication via **ASP.NET Core Identity** (Identity API endpoints)
- Basic roles: **Admin** / **Member** (seeded in Development)
- Client management
- Client Unit management (team/position as `TeamName` + `PositionName`)
- Interview Log CRUD (with multiple questions)
- Search interview logs with filters + pagination

---

## Tech stack

- **.NET 8**
- **ASP.NET Core Minimal APIs** (API)
- **Blazor** (Web UI)
- **EF Core** + **Npgsql**
- **PostgreSQL 16**
- **Docker / Docker Compose**

---

## Run with Docker Compose

### Prerequisites
- Docker Desktop (or Docker Engine) with Compose support

### Start

```sh
docker compose up --build
```

### URLs
- Web UI: http://localhost:5280
- API (Swagger, Development): http://localhost:5200/swagger
- Postgres: `localhost:5432`
  - user: `postgres`
  - password: `postgres`
  - db: `InterviewAtlas`

### Seeded users (Development)
Docker Compose starts the API in `Development` and seeds default users/roles:
- Admin
  - Email: `admin@local`
  - Password: `Admin123$`
- Member
  - Email: `member@local`
  - Password: `Member123$`

You can change these via environment variables in `docker-compose.yml`:
- `Seed__AdminEmail`, `Seed__AdminPassword`
- `Seed__MemberEmail`, `Seed__MemberPassword`

### Stop & clean up

```sh
docker compose down
```

To remove volumes (this deletes the database data):

```sh
docker compose down -v
```

---

## How authentication/authorization works (current POC)

Current state (POC):
- The API exposes Identity endpoints via `MapIdentityApi<ApplicationUser>()`.
- API endpoints are protected with `[Authorize]` and `[Authorize(Roles = "Admin")]`.
- Ownership logic for interview logs is implemented in the service layer (Admin can edit all; others only their own).

### If we continue the project
If the project evolves beyond a POC, **this part will change**:
- Authentication mechanism might move to a more standard production setup (e.g., external IdP, OIDC, JWT/BFF, etc.).
- Authorization will likely evolve beyond simple role checks.
- The current **role/claim approach** may be replaced with a more granular permission model (policies/permissions/ABAC, etc.).

---

## Repository notes

- Database migrations are applied on API startup (Development setup).
- Error handling is done via a simple global middleware (returns `application/problem+json`).

---

## Disclaimer

This repository is shared for demo/interview/learning purposes.
Do not treat it as a production-ready reference implementation.

