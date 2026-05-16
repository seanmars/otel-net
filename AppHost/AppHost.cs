var builder = DistributedApplication.CreateBuilder(args);

var grafana = builder.AddContainer("grafana-lgtm", "grafana/otel-lgtm")
    .WithImageTag("latest")
    .WithEndpoint(targetPort: 3000, port: 3000, name: "grafana", scheme: "http")
    .WithEndpoint(targetPort: 4317, port: 4317, name: "otlp-grpc", scheme: "http")
    .WithEndpoint(targetPort: 4318, port: 4318, name: "otlp-http", scheme: "http")
    .WithEnvironment("GF_AUTH_ANONYMOUS_ENABLED", "true")
    .WithEnvironment("GF_AUTH_ANONYMOUS_ORG_ROLE", "Admin")
    .WithEnvironment("GF_AUTH_DISABLE_LOGIN_FORM", "true")
    .WithVolume("grafana-lgtm-data", "/data");

var otlpGrpc = grafana.GetEndpoint("otlp-grpc");

var webapi = builder.AddProject<Projects.WebApi>("webapi")
    .WithEnvironment(ctx =>
    {
        // Override Aspire dashboard's auto-injected OTLP env vars so telemetry
        // is sent to Grafana LGTM instead. Callback form runs after Aspire's
        // own injection callback, so these values win the merge.
        ctx.EnvironmentVariables["OTEL_EXPORTER_OTLP_ENDPOINT"] = otlpGrpc;
        ctx.EnvironmentVariables["OTEL_EXPORTER_OTLP_PROTOCOL"] = "grpc";
        ctx.EnvironmentVariables["OTEL_SERVICE_NAME"] = "webapi";
        ctx.EnvironmentVariables["OTEL_RESOURCE_ATTRIBUTES"] =
            "service.namespace=otel-net,deployment.environment=development";
        // Drop the dashboard API-key header so it doesn't leak to Grafana.
        ctx.EnvironmentVariables.Remove("OTEL_EXPORTER_OTLP_HEADERS");
    })
    .WaitFor(grafana);

builder.AddViteApp("vue-app", workingDirectory: "../vue-app", packageManager: "pnpm")
    .WithPnpmPackageInstallation()
    .WithReference(webapi)
    .WaitFor(webapi)
    .WithEnvironment("VITE_API_URL", webapi.GetEndpoint("http"))
    .WithExternalHttpEndpoints();

builder.Build().Run();
