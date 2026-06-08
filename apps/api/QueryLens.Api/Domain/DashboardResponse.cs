namespace QueryLens.Api.Domain;

public sealed record DashboardResponse(
    IEnumerable<QueryStat> TopSlowQueries,
    IEnumerable<TableSize> LargestTables,
    IEnumerable<IndexInfo> Indexes,
    IEnumerable<TuningRecommendation> Recommendations);

