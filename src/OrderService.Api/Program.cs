using Serilog;
using OrderService.Api.Endpoints;
using OrderService.Api.Extensions;
using OrderService.Api.Middleware;
using OrderService.Application;
using OrderService.Infrastructure;
using OrderService.Infrastructure.Telemetry;

try
{

    // if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
    // {
    //     var listener = new OtelInternalLogger();
    //     AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
    // }

    var builder = WebApplication.CreateBuilder(args);

    Log.Information("Iniciando a aplicação OrderService.Api");

    builder.Configuration
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
        .AddJsonFile($"secrets/appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
        .AddEnvironmentVariables(); // Garante que as variáveis do Docker Compose ainda funcionem e sobreponham as dos ficheiros

    // Registro de Serviços em Camadas
    builder.Services
        .AddApplicationServices()
        .AddInfrastructureServices(builder.Configuration)
        .AddTelemetry(builder.Configuration);

    // Registro de Serviços da API usando os Métodos de Extensão
    builder.Services
        .AddCorsPolicy()
        .AddSecurityServices(builder.Configuration)
        .AddCacheServices(builder.Configuration)
        .AddApiVersioningConfiguration()
        .AddSwaggerDocumentation()
        .AddHealthCheckServices(builder.Configuration)
        .AddMiddlewareServices();

    builder.Services.AddEndpointsApiExplorer();

    builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    {
        SerilogExtensions.LoggerConfiguration(loggerConfiguration, context);
    });

    var app = builder.Build();

    // Configuração do Pipeline de Middlewares
    app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<IdempotencyMiddleware>();

    // app.UseHttpsRedirection();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            var descriptions = app.DescribeApiVersions();
            descriptions.Select(desc => new
            {
                Url = $"/swagger/{desc.GroupName}/swagger.json",
                Name = desc.GroupName.ToUpperInvariant()
            }).ToList().ForEach(item => options.SwaggerEndpoint(item.Url, item.Name));
        });
    }

    app.UseRouting();
    app.UseCors("_myAllowSpecificOrigins"); // Usa a política definida na extensão

    // Comentei para podermos focar em outras coisas
    // app.UseAuthentication();
    // app.UseAuthorization();

    app.MapHealthChecks("/health");
    app.MapOrderEndpoints();

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "A aplicação falhou ao iniciar.");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }

public class OtelInternalLogger : System.Diagnostics.Tracing.EventListener
{
    protected override void OnEventSourceCreated(System.Diagnostics.Tracing.EventSource eventSource)
    {
        if (eventSource.Name.StartsWith("OpenTelemetry"))
        {
            EnableEvents(eventSource, System.Diagnostics.Tracing.EventLevel.LogAlways, System.Diagnostics.Tracing.EventKeywords.All);
        }
    }

    protected override void OnEventWritten(System.Diagnostics.Tracing.EventWrittenEventArgs eventData)
    {
        var message = eventData.Payload?.FirstOrDefault()?.ToString() ?? string.Empty;
        Console.WriteLine($"Otel-Internal: {eventData.EventSource.Name} - {message}");
    }
}