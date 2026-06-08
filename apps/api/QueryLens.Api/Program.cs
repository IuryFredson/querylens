using QueryLens.Api.Domain;
using QueryLens.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<IMetricsProvider, DemoMetricsProvider>();
builder.Services.AddSingleton<RecommendationEngine>();

var app = builder.Build();

app.UseCors();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/dashboard", (IMetricsProvider metricsProvider, RecommendationEngine recommendationEngine) =>
{
    var snapshot = metricsProvider.GetSnapshot();
    var recommendations = recommendationEngine.Generate(snapshot).ToArray();

    return Results.Ok(new DashboardResponse(
        snapshot.QueryStats.OrderByDescending(query => query.AverageDurationMs).Take(5),
        snapshot.TableSizes.OrderByDescending(table => table.RowCount).Take(5),
        snapshot.Indexes,
        recommendations));
});

app.MapGet("/api/query-stats", (IMetricsProvider metricsProvider) =>
{
    return Results.Ok(metricsProvider.GetSnapshot().QueryStats.OrderByDescending(query => query.AverageDurationMs));
});

app.MapGet("/api/table-sizes", (IMetricsProvider metricsProvider) =>
{
    return Results.Ok(metricsProvider.GetSnapshot().TableSizes.OrderByDescending(table => table.RowCount));
});

app.MapGet("/api/indexes", (IMetricsProvider metricsProvider) =>
{
    return Results.Ok(metricsProvider.GetSnapshot().Indexes.OrderBy(index => index.TableName).ThenBy(index => index.IndexName));
});

app.MapGet("/api/recommendations", (IMetricsProvider metricsProvider, RecommendationEngine recommendationEngine) =>
{
    return Results.Ok(recommendationEngine.Generate(metricsProvider.GetSnapshot()));
});

app.MapPost("/api/connection-profiles", (ConnectionProfileRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Engine) ||
        string.IsNullOrWhiteSpace(request.Host) ||
        string.IsNullOrWhiteSpace(request.DatabaseName))
    {
        return Results.BadRequest(new { error = "Name, engine, host, and databaseName are required." });
    }

    var profile = new ConnectionProfile(
        Guid.NewGuid(),
        request.Name.Trim(),
        request.Engine.Trim(),
        request.Host.Trim(),
        request.Port,
        request.DatabaseName.Trim(),
        request.Username?.Trim(),
        DateTimeOffset.UtcNow);

    return Results.Created($"/api/connection-profiles/{profile.Id}", profile);
});

app.Run();

public partial class Program;

