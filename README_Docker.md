# InterviewAtlas – Docker Compose

This repo can be started with a single command using Docker Compose.

## Services
- **db**: PostgreSQL 16
- **api**: ASP.NET Core API (Swagger enabled in Development)
- **web**: Blazor Server UI

## Quick start

```powershell
cd C:\Users\kukurt\RiderProjects\InterviewAtlas
docker compose up --build
```

## URLs
- API Swagger: http://localhost:5200/swagger
- Web UI: http://localhost:5280
- Postgres: localhost:5432 (user: `postgres`, password: `postgres`, db: `InterviewAtlas`)

## Default seeded admin (Development)
- Email: `admin@local`
- Password: `Admin123$`

## Notes
- The API container uses `ConnectionStrings__Default` pointing to the `db` service.
- The Web UI calls the API using `Api__BaseUrl=http://api:8080` (internal Docker network).
