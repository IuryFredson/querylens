namespace QueryLens.Api.Domain;

public sealed record TableSize(
    string SchemaName,
    string TableName,
    long RowCount,
    decimal ReservedMb,
    decimal UsedMb);

