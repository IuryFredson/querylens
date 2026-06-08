namespace QueryLens.Api.Domain;

public sealed record TuningRecommendation(
    string Code,
    string Severity,
    string Title,
    string Detail,
    string TableName,
    string? QueryHash);

