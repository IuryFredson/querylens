using QueryLens.Api.Domain;

namespace QueryLens.Api.Services;

public sealed class DemoMetricsProvider : IMetricsProvider
{
    public MetricsSnapshot GetSnapshot()
    {
        var queries = new[]
        {
            new QueryStat(
                "0xA18F",
                "SELECT * FROM dbo.Orders WHERE Status = @status ORDER BY CreatedAt DESC",
                "dbo",
                "Orders",
                new[] { "Status", "CreatedAt" },
                1840,
                420.7,
                2430.2,
                DateTimeOffset.UtcNow.AddMinutes(-8),
                UsesFullScan: true),
            new QueryStat(
                "0xB42C",
                "SELECT CustomerId, SUM(Total) FROM dbo.Orders GROUP BY CustomerId",
                "dbo",
                "Orders",
                Array.Empty<string>(),
                310,
                188.4,
                980.1,
                DateTimeOffset.UtcNow.AddMinutes(-27),
                UsesFullScan: true),
            new QueryStat(
                "0xC77D",
                "SELECT Id, Email FROM dbo.Customers WHERE Email = @email",
                "dbo",
                "Customers",
                new[] { "Email" },
                920,
                12.6,
                44.8,
                DateTimeOffset.UtcNow.AddMinutes(-3),
                UsesFullScan: false)
        };

        var tables = new[]
        {
            new TableSize("dbo", "Orders", 1250000, 512.4m, 449.8m),
            new TableSize("dbo", "AuditLog", 2450000, 910.1m, 870.2m),
            new TableSize("dbo", "Customers", 68000, 88.7m, 72.9m)
        };

        var indexes = new[]
        {
            new IndexInfo("dbo", "Orders", "PK_Orders", true, new[] { "Id" }, Array.Empty<string>()),
            new IndexInfo("dbo", "Orders", "IX_Orders_CustomerId", false, new[] { "CustomerId" }, Array.Empty<string>()),
            new IndexInfo("dbo", "Customers", "PK_Customers", true, new[] { "Id" }, Array.Empty<string>()),
            new IndexInfo("dbo", "Customers", "IX_Customers_Email", false, new[] { "Email" }, Array.Empty<string>())
        };

        return new MetricsSnapshot(queries, tables, indexes);
    }
}

