namespace AppHost;

public static class ResourceWithEnvironmentExtension
{
    public static IResourceBuilder<T> WithExtraOtelEnvironment<T>(this IResourceBuilder<T> resource)
        where T : IResourceWithEnvironment
    {
        return resource
            .WithEnvironment(ctx =>
            {
                ctx.EnvironmentVariables["EXTRA_OTEL_EXPORTER_OTLP_ENDPOINT"] = "http://localhost:4317";
                ctx.EnvironmentVariables["EXTRA_OTEL_EXPORTER_OTLP_PROTOCOL"] = "grpc";
                ctx.EnvironmentVariables["EXTRA_OTEL_SERVICE_NAME"] = "webapi";
                /*
                 * ┌────────────────────────────────────┬─────────────────────────────────────────────────────────┐
                 * │                屬性                 │                          作用                           │
                 * ├────────────────────────────────────┼─────────────────────────────────────────────────────────┤
                 * │ service.namespace=otel-net         │ 邏輯分組。把屬於同一個系統的多個服務歸在 otel-net               │
                 * │                                    │ 命名空間下,方便在後端做歸類與查詢。                            │
                 * ├────────────────────────────────────┼─────────────────────────────────────────────────────────┤
                 * │ deployment.environment=development │ 標記環境別。讓你能在同一個觀測後端區分 development /            │
                 * │                                    │ staging / production 的資料,避免混在一起。                  │
                 * └────────────────────────────────────┴─────────────────────────────────────────────────────────┘
                 */
                ctx.EnvironmentVariables["EXTRA_OTEL_RESOURCE_ATTRIBUTES"] =
                    "service.namespace=otel-net,deployment.environment=development";
            });
    }
}