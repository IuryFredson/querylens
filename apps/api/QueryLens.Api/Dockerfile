FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY apps/api/QueryLens.Api/QueryLens.Api.csproj apps/api/QueryLens.Api/
RUN dotnet restore apps/api/QueryLens.Api/QueryLens.Api.csproj
COPY apps/api/QueryLens.Api apps/api/QueryLens.Api
RUN dotnet publish apps/api/QueryLens.Api/QueryLens.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "QueryLens.Api.dll"]

