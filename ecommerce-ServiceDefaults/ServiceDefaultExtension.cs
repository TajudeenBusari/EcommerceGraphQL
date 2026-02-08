using Consul;
using ecommerce_ServiceDefaults.Consul;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace ecommerce_ServiceDefaults;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceDefaultExtension
{
    /*
     * DOC: https://aspire.dev/fundamentals/service-defaults/
     * The AddServiceDefaults method extends the IHostApplicationBuilder
     * to include a set of default services and configurations commonly used in microservices.
     * This includes health checks, HTTP client with resilience policies,
     * OpenTelemetry for tracing and metrics, and Consul for service discovery.
     * //TODO: can WebApplicationBuilder be used here?
     */
    public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ConfigureServiceOpenTelemetry();
        builder.Services.AddHealthChecks();
        builder.Services.AddServiceDiscovery();
        builder.AddConsulDefaults();
        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            // Resilience by default
            http.AddStandardResilienceHandler();
            
            //Aspire service discovery integration (optional)
            http.AddServiceDiscovery();
        });
        
        return builder;
    }

    // OpenTelemetry configuration
    private static IHostApplicationBuilder ConfigureServiceOpenTelemetry(this IHostApplicationBuilder builder)
    {
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });
        builder.Services.AddOpenTelemetry().ConfigureResource(resource =>

                resource.AddService(builder.Environment.ApplicationName))
            .WithTracing(tracing =>
            {
                if (builder.Environment.IsDevelopment())
                {
                    tracing.SetSampler(new AlwaysOnSampler());
                }

                tracing.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation();
            })
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation();
            });
        builder.AddOpenTelemetryExporters();
        
        return builder;
    }
    
    // OpenTelemetry exporters
    private static IHostApplicationBuilder AddOpenTelemetryExporters(this IHostApplicationBuilder builder)
    {
        var useOtlpExporter = !string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);
        if (useOtlpExporter)
        {
            builder.Services.Configure<OpenTelemetryLoggerOptions>(logging => logging.AddOtlpExporter());
            builder.Services.ConfigureOpenTelemetryMeterProvider(metric => metric.AddOtlpExporter());
            builder.Services.ConfigureOpenTelemetryTracerProvider(tracing => tracing.AddOtlpExporter());
        }

        return builder;
    }
    
    // consul default
    private static IHostApplicationBuilder AddConsulDefaults(this IHostApplicationBuilder builder)
    {
        var configuration = builder.Configuration;
        var services = builder.Services;
        services.Configure<ConsulOptions>(configuration.GetSection("consul"));
        services.AddSingleton<IConsulClient>(_ =>
            new ConsulClient(config =>
            {
                config.Address = new Uri(configuration.GetConnectionString("consul") ?? "http://localhost:8500");
            }));
        services.AddHostedService<ConsulRegistrationService>();
        return builder;
    }
}