# QueryLens API Notes

The current API serves deterministic demo data from an in-memory provider. Endpoint shapes should remain stable when the provider is replaced by SQL Server DMV collection.

## Connection Profiles

`POST /api/connection-profiles` accepts:

```json
{
  "name": "Local SQL Server",
  "engine": "SqlServer",
  "host": "localhost",
  "port": 14333,
  "databaseName": "QueryLensDemo",
  "username": "sa"
}
```

Passwords are intentionally excluded from the contract.

