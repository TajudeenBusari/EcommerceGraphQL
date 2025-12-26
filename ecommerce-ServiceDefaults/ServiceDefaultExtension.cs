using Consul;
using ecommerce_ServiceDefaults.Consul;
using Microsoft.Extensions.Configuration;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace ecommerce_ServiceDefaults;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceDefaultExtension
{
    //TODO: can WebApplicationBuilder be used here?
    public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        
        // Add default services, configurations, or middleware here
        // For example, adding logging, configuration settings, etc.
        var services = builder.Services;
        var configuration = builder.Configuration;

        // health checks
        services.AddHealthChecks();
        
        // HTTP Client + resilience policies can be added here as defaults
        services.AddHttpClient("defaultClient")
            .AddStandardResilienceHandler();
        
        // OpenTelemetry, Logging, etc. can be added here as needed
        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(builder.Environment.ApplicationName))
            .WithTracing(tracing =>
            {
                tracing.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();
            })
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();
            });

        // consul, jaeger, prometheus exporters can be added here as needed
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