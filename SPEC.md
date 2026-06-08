# QueryLens Specification

## Purpose

QueryLens demonstrates practical database observability for SQL Server: finding slow queries, understanding table and index shape, and producing concrete tuning recommendations.

## MVP Scope

The MVP provides a deterministic dashboard backed by demo metrics. It is designed so the metrics provider can later be replaced by SQL Server DMV collection without changing the API contract.

## Core Capabilities

- Register a database connection profile using safe metadata.
- Display top slow query samples.
- Show execution count, average duration, max duration, and last execution time.
- Show table row counts and reserved/used space.
- List indexes by table with uniqueness and included columns.
- Generate rule-based recommendations.

## Out Of Scope For MVP

- Persisting raw database credentials.
- Encrypted secret storage.
- Background collection workers.
- PostgreSQL support.
- Query plan visualization.

## Recommendation Rules

- A query with high average duration is flagged for tuning.
- A query with repeated full scans is flagged as a scan warning.
- A frequently executed query with filter columns not covered by indexes becomes a missing index candidate.
- A large table without useful nonclustered indexes is flagged for index review.

## Security Model

The API accepts only connection metadata for profile registration. Credentials are expected to come from environment variables or local secret stores outside Git.

