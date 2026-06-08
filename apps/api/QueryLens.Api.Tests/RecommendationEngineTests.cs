using QueryLens.Api.Domain;
using QueryLens.Api.Services;
using Xunit;

namespace QueryLens.Api.Tests;

public sealed class RecommendationEngineTests
{
    [Fact]
    public void GenerateFlagsHighAverageDuration()
    {
        var snapshot = SnapshotWith(
            new QueryStat("hash-1", "SELECT * FROM dbo.Orders", "dbo", "Orders", Array.Empty<string>(), 10, 900, 1200, DateTimeOffset.UtcNow, false),
            tables: Array.Empty<TableSize>(),
            indexes: Array.Empty<IndexInfo>());

        var recommendations = new RecommendationEngine().Generate(snapshot).ToArray();

        Assert.Contains(recommendations, item => item.Code == "HIGH_AVG_DURATION" && item.Severity == "High");
    }

    [Fact]
    public void GenerateFlagsMissingIndexForFrequentFilteredQuery()
    {
        var snapshot = SnapshotWith(
            new QueryStat("hash-2", "SELECT * FROM dbo.Orders WHERE Status = @status", "dbo", "Orders", new[] { "Status" }, 800, 80, 300, DateTimeOffset.UtcNow, false),
            tables: Array.Empty<TableSize>(),
            indexes: new[] { new IndexInfo("dbo", "Orders", "IX_Orders_CustomerId", false, new[] { "CustomerId" }, Array.Empty<string>()) });

        var recommendations = new RecommendationEngine().Generate(snapshot).ToArray();

        Assert.Contains(recommendations, item => item.Code == "MISSING_INDEX_CANDIDATE");
    }

    [Fact]
    public void GenerateDoesNotFlagMissingIndexWhenFilterColumnsAreCovered()
    {
        var snapshot = SnapshotWith(
            new QueryStat("hash-3", "SELECT * FROM dbo.Customers WHERE Email = @email", "dbo", "Customers", new[] { "Email" }, 900, 20, 50, DateTimeOffset.UtcNow, false),
            tables: Array.Empty<TableSize>(),
            indexes: new[] { new IndexInfo("dbo", "Customers", "IX_Customers_Email", false, new[] { "Email" }, Array.Empty<string>()) });

        var recommendations = new RecommendationEngine().Generate(snapshot).ToArray();

        Assert.DoesNotContain(recommendations, item => item.Code == "MISSING_INDEX_CANDIDATE");
    }

    [Fact]
    public void GenerateFlagsLargeTableWithoutSecondaryIndex()
    {
        var snapshot = SnapshotWith(
            queries: Array.Empty<QueryStat>(),
            tables: new[] { new TableSize("dbo", "AuditLog", 2_500_000, 900, 870) },
            indexes: new[] { new IndexInfo("dbo", "AuditLog", "PK_AuditLog", true, new[] { "Id" }, Array.Empty<string>()) });

        var recommendations = new RecommendationEngine().Generate(snapshot).ToArray();

        Assert.Contains(recommendations, item => item.Code == "LARGE_TABLE_INDEX_REVIEW");
    }

    private static MetricsSnapshot SnapshotWith(
        QueryStat query,
        IReadOnlyList<TableSize> tables,
        IReadOnlyList<IndexInfo> indexes)
    {
        return SnapshotWith(new[] { query }, tables, indexes);
    }

    private static MetricsSnapshot SnapshotWith(
        IReadOnlyList<QueryStat> queries,
        IReadOnlyList<TableSize> tables,
        IReadOnlyList<IndexInfo> indexes)
    {
        return new MetricsSnapshot(queries, tables, indexes);
    }
}
