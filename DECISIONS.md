# QueryLens Decisions

## 2026-06-08: Use ASP.NET Core And Angular

The project follows the preferred stack from the orchestration notes: ASP.NET Core for the backend, Angular for the frontend, SQL Server as the primary database target, and xUnit for tests.

## 2026-06-08: Start With Deterministic Demo Metrics

The MVP uses an in-memory demo metrics provider instead of directly querying SQL Server DMVs. This keeps the API runnable without storing database credentials and makes recommendation tests deterministic. The provider boundary is explicit so SQL Server DMV collection can replace it later.

## 2026-06-08: Do Not Persist Raw Credentials

Connection profile registration stores only safe metadata such as profile name, engine, host, port, database name, and username. Passwords must come from `.env`, local user secrets, or another non-committed source until encrypted credential storage is implemented.

## 2026-06-08: Use Rule-Based Recommendations First

Recommendations are intentionally simple and explainable. They classify high average duration, repeated full scans, missing index candidates, and large tables without useful indexes before adding more advanced query-plan analysis.

