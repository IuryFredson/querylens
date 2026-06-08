# QueryLens

QueryLens is a small database observability and query tuning platform focused on SQL Server. The MVP exposes slow query samples, table sizes, index inventory, and rule-based tuning recommendations through an ASP.NET Core API and an Angular dashboard.

## Stack

- ASP.NET Core 8 minimal API
- xUnit tests for recommendation rules
- Angular standalone UI
- SQL Server 2022 via Docker Compose
- Demo metrics provider for deterministic local development

## Project Layout

```text
querylens/
  apps/api/QueryLens.Api
  apps/api/QueryLens.Api.Tests
  apps/web
  docs
  infra/sqlserver
```

## Local Setup

1. Copy environment values:

```bash
cp .env.example .env
```

1. Start SQL Server:

```bash
docker compose up -d sqlserver
```

1. Seed demo database after SQL Server is healthy:

```bash
/opt/mssql-tools18/bin/sqlcmd -S localhost,14333 -U sa -P Your_strong_password123 -C -i infra/sqlserver/seed.sql
```

1. Run the API:

```bash
dotnet run --project apps/api/QueryLens.Api
```

1. Run the web app:

```bash
cd apps/web
npm install
npm start
```

The dashboard expects the API at `http://localhost:5088`.

## API Endpoints

- `GET /health`
- `GET /api/dashboard`
- `GET /api/query-stats`
- `GET /api/table-sizes`
- `GET /api/indexes`
- `GET /api/recommendations`
- `POST /api/connection-profiles`

Connection profiles store only safe metadata in the MVP. Raw credentials stay in environment variables or local-only configuration.

## Verification

```bash
dotnet build apps/api/QueryLens.Api/QueryLens.Api.csproj
dotnet test apps/api/QueryLens.Api.Tests/QueryLens.Api.Tests.csproj
cd apps/web && npm install && npm run build
```

This environment currently lacks the .NET SDK, so API build/test commands must be run on a machine with .NET 8 installed.

