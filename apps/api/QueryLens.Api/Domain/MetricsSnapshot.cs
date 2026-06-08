namespace QueryLens.Api.Domain;

public sealed record MetricsSnapshot(
    IReadOnlyList<QueryStat> QueryStats,
    IReadOnlyList<TableSize> TableSizes,
    IReadOnlyList<IndexInfo> Indexes);

