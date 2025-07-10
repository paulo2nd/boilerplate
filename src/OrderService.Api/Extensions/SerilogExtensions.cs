using Serilog;
using Serilog.Events;
using Serilog.Filters;
using System.Reflection;

namespace OrderService.Api.Extensions;

public static class SerilogExtensions
{
    public static void LoggerConfiguration(LoggerConfiguration loggerConfiguration, HostBuilderContext context)
    {
        var logEventLevel = LogEventLevel.Information;
        var sLogEventLevel = context.Configuration.GetValue<string>("Logging:LogLevel:Default");

        if (!string.IsNullOrWhiteSpace(sLogEventLevel))
            logEventLevel = (LogEventLevel)Enum.Parse(typeof(LogEventLevel), sLogEventLevel);

        var assembly = Assembly.GetExecutingAssembly().GetName();
        loggerConfiguration.MinimumLevel.Override("System", logEventLevel)
            .MinimumLevel.Override("Microsoft", logEventLevel)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", logEventLevel)
            .MinimumLevel.Is(logEventLevel)
            .Enrich.FromLogContext()
            .Filter.ByExcluding(Matching.FromSource("Microsoft.AspNetCore.StaticFiles"))
            .Filter.ByExcluding(z => z.MessageTemplate.Text.Contains("Business error"))
            .Enrich.WithCorrelationId()
            .Filter.ByExcluding(z => z.Properties.ContainsKey("RequestPath") && z.Properties["RequestPath"].ToString().Contains("/health"))
            .Enrich.WithProperty("Assembly", $"{assembly.Name}")
            .Enrich.WithProperty("Version", $"{assembly.Version}")
            .Enrich.WithProperty("Application", $"{assembly.Name}")
            .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}" +
            "{Properties:j}{NewLine}{Exception}", restrictedToMinimumLevel: logEventLevel);

        var otlpEndpoint = context.Configuration.GetValue<string>("Otel:Exporter:Otlp:Endpoint");

        if (string.IsNullOrWhiteSpace(otlpEndpoint))
        {
            Log.Error("O valor de configuração 'Otel:Exporter:Otlp:Endpoint' está ausente ou vazio.");
            return;
        }

        var serviceName = context.Configuration.GetValue<string>("Otel:ServiceName") ?? context.HostingEnvironment.ApplicationName;

        loggerConfiguration
            .WriteTo.OpenTelemetry(options =>
            {
                options.Endpoint = otlpEndpoint;
                options.Protocol = Serilog.Sinks.OpenTelemetry.OtlpProtocol.HttpProtobuf;
                options.ResourceAttributes = new Dictionary<string, object>
                {
                    ["service.name"] = serviceName
                };
            });
    }
}
