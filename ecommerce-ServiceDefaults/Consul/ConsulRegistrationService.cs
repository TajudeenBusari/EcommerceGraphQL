// <copyright file="ConsulRegistrationService.cs" company="TJTECHY">
// Copyright (c) TJTECHY. All rights reserved.
//EcommerceMicroservicesDotNet
// </copyright>

using Consul;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ecommerce_ServiceDefaults.Consul;

internal sealed class ConsulRegistrationService : IHostedService
{
    private readonly IConsulClient _consulClient;
    private readonly ConsulOptions _consulOptions;
    private readonly ILogger<ConsulRegistrationService> _logger;

    public ConsulRegistrationService(IConsulClient consulClient, IOptions<ConsulOptions> consulOptions, ILogger<ConsulRegistrationService> logger)
    {
        _consulClient = consulClient;
        _consulOptions = consulOptions.Value;
        _logger = logger;
    }
    
    /// <summary>
    /// this method is called when the application is starting.
    /// </summary>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var service = _consulOptions.ServiceOptions;
        var registration = new AgentServiceRegistration()
        {
            ID = string.IsNullOrWhiteSpace(service.ServiceId)
                ? $"{service.ServiceName}-{Guid.NewGuid()}"
                : service.ServiceId,
            Name = service.ServiceName,
            Address = service.ServiceAddress,
            Port = service.ServicePort,
            Checks =
            [
                new AgentServiceCheck
                {
                    HTTP = $"http://{service.ServiceAddress}:{service.ServicePort}{service.HealthCheckEndpoint}",
                    Interval = TimeSpan.FromSeconds(10),
                    Timeout = TimeSpan.FromSeconds(5),
                    DeregisterCriticalServiceAfter = TimeSpan.FromMinutes(1),
                },
            ],
        };
        
        _logger.LogInformation(
            "Registering service {ServiceName} with ID {ServiceId} to Consul at {Address}:{Port}",
            service.ServiceName,
            service.ServiceId,
            service.ServiceAddress,
            service.ServicePort);
        
        await _consulClient.Agent.ServiceRegister(registration, cancellationToken);
    }
    
    /// <summary>
    /// this method is called when the application is stopping.
    /// </summary>
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        var service = _consulOptions.ServiceOptions;
        if (!string.IsNullOrWhiteSpace(service.ServiceId))
        {
            _logger.LogInformation(
                "Deregistering service {ServiceName} with ID {ServiceId} from Consul",
                service.ServiceName,
                service.ServiceId);
            await _consulClient.Agent.ServiceDeregister(service.ServiceId, cancellationToken);
        }
    }
}