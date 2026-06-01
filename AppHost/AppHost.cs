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
    .WithEnvironment("OVERRIDE_OTEL_EXPORTER_OTLP_ENDPOINT", otlpGrpc)
    .WithEnvironment("OVERRIDE_OTEL_EXPORTER_OTLP_PROTOCOL", "grpc")
    .WithEnvironment("OVERRIDE_OTEL_SERVICE_NAME", "webapi")
    .WithEnvironment("OVERRIDE_OTEL_RESOURCE_ATTRIBUTES",
        "service.namespace=otel-net,deployment.environment=development")
    .WaitFor(grafana);

builder.AddViteApp("vue-app", workingDirectory: "../vue-app", packageManager: "pnpm")
    .WithPnpmPackageInstallation()
    .WithReference(webapi)
    .WaitFor(webapi)
    .WithEnvironment("VITE_API_URL", webapi.GetEndpoint("http"))
    .WithExternalHttpEndpoints();

builder.Build().Run();