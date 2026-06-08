using QueryLens.Api.Domain;

namespace QueryLens.Api.Services;

public interface IMetricsProvider
{
    MetricsSnapshot GetSnapshot();
}

