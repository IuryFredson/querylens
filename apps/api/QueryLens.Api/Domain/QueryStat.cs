namespace QueryLens.Api.Domain;

public sealed record QueryStat(
    string QueryHash,
    string SqlText,
    string SchemaName,
    string TableName,
    IReadOnlyList<string> FilterColumns,
    long ExecutionCount,
    double AverageDurationMs,
    double MaxDurationMs,
    DateTimeOffset LastExecutionTime,
    bool UsesFullScan);

