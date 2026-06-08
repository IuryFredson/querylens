# QueryLens Tasks

## Completed

- Created QueryLens project structure.
- Added ASP.NET Core API contract and demo metrics provider.
- Added rule-based recommendation engine.
- Added xUnit coverage for recommendation classification.
- Added Angular dashboard implementation.
- Added Docker Compose with SQL Server dependency.
- Added SQL Server demo seed script.
- Documented setup, scope, and decisions.

## Pending

- Install .NET 8 SDK locally and run:
  - `dotnet build apps/api/QueryLens.Api/QueryLens.Api.csproj`
  - `dotnet test apps/api/QueryLens.Api.Tests/QueryLens.Api.Tests.csproj`
- Run `cd apps/web && npm install && npm run build`.
- Create GitHub repository if it does not exist:
  - `gh repo create IuryFredson/querylens --public --source . --remote origin --push`
- Open a pull request after pushing:
  - `gh pr create --fill`
- Replace demo metrics provider with SQL Server DMV collection.
- Add persistent storage for safe connection profile metadata.

