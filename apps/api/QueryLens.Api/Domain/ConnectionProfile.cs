namespace QueryLens.Api.Domain;

public sealed record ConnectionProfile(
    Guid Id,
    string Name,
    string Engine,
    string Host,
    int Port,
    string DatabaseName,
    string? Username,
    DateTimeOffset CreatedAt);

public sealed record ConnectionProfileRequest(
    string Name,
    string Engine,
    string Host,
    int Port,
    string DatabaseName,
    string? Username);

