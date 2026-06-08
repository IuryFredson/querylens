using QueryLens.Api.Domain;

namespace QueryLens.Api.Services;

public sealed class RecommendationEngine
{
    private const double SlowAverageDurationMs = 250;
    private const long FrequentExecutionThreshold = 500;
    private const long LargeTableRowThreshold = 1_000_000;

    public IEnumerable<TuningRecommendation> Generate(MetricsSnapshot snapshot)
    {
        foreach (var query in snapshot.QueryStats)
        {
            if (query.AverageDurationMs >= SlowAverageDurationMs)
            {
                yield return new TuningRecommendation(
                    "HIGH_AVG_DURATION",
                    "High",
                    "High average query duration",
                    $"Average duration is {query.AverageDurationMs:n1} ms across {query.ExecutionCount:n0} executions.",
                    query.TableName,
                    query.QueryHash);
            }

            if (query.UsesFullScan && query.ExecutionCount >= FrequentExecutionThreshold)
            {
                yield return new TuningRecommendation(
                    "REPEATED_FULL_SCAN",
                    "Medium",
                    "Repeated full scan",
                    "The query frequently scans the table. Review predicates, indexes, and selected columns.",
                    query.TableName,
                    query.QueryHash);
            }

            if (query.FilterColumns.Count > 0 &&
                query.ExecutionCount >= FrequentExecutionThreshold &&
                !HasCoveringIndex(snapshot.Indexes, query.TableName, query.FilterColumns))
            {
                yield return new TuningRecommendation(
                    "MISSING_INDEX_CANDIDATE",
                    "Medium",
                    "Missing index candidate",
                    $"No existing index starts with the filter columns: {string.Join(", ", query.FilterColumns)}.",
                    query.TableName,
                    query.QueryHash);
            }
        }

        foreach (var table in snapshot.TableSizes)
        {
            if (table.RowCount >= LargeTableRowThreshold && !HasUsefulNonClusteredIndex(snapshot.Indexes, table.TableName))
            {
                yield return new TuningRecommendation(
                    "LARGE_TABLE_INDEX_REVIEW",
                    "Medium",
                    "Large table without useful secondary indexes",
                    $"Table has {table.RowCount:n0} rows and no non-unique secondary index in the current inventory.",
                    table.TableName,
                    null);
            }
        }
    }

    private static bool HasCoveringIndex(IEnumerable<IndexInfo> indexes, string tableName, IReadOnlyList<string> filterColumns)
    {
        return indexes
            .Where(index => string.Equals(index.TableName, tableName, StringComparison.OrdinalIgnoreCase))
            .Any(index => filterColumns.All(column => index.KeyColumns.Contains(column, StringComparer.OrdinalIgnoreCase)));
    }

    private static bool HasUsefulNonClusteredIndex(IEnumerable<IndexInfo> indexes, string tableName)
    {
        return indexes.Any(index =>
            string.Equals(index.TableName, tableName, StringComparison.OrdinalIgnoreCase) &&
            !index.IsUnique &&
            index.KeyColumns.Count > 0);
    }
}

