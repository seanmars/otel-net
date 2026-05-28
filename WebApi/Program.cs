var builder = WebApplication.CreateBuilder(args);

var otel = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT");
Console.WriteLine($"OTEL Exporter Endpoint: {otel}");

builder.AddServiceDefaults();

const string corsPolicyName = "vue-app";
builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicyName, policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(corsPolicyName);
app.UseAuthorization();

app.MapControllers();

app.Run();
