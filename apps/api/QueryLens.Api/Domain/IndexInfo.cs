namespace QueryLens.Api.Domain;

public sealed record IndexInfo(
    string SchemaName,
    string TableName,
    string IndexName,
    bool IsUnique,
    IReadOnlyList<string> KeyColumns,
    IReadOnlyList<string> IncludedColumns);

