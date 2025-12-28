// <copyright file="ConsulOptions.cs" company="TJTECHY">
// Copyright (c) TJTECHY. All rights reserved.
//EcommerceMicroservicesDotNet
// </copyright>

using Microsoft.Extensions.Configuration;

namespace ecommerce_ServiceDefaults.Consul;

/// <summary>
/// the ConfigurationKeyName attributes map to the nested configuration keys in appsettings.json
/// E.g., Consul:ServiceOptions:ServiceName map to consul:service:name
/// </summary>
public sealed class ConsulOptions
{
    [ConfigurationKeyName("host")]
    public string Host { get; set; } = "localhost";
    [ConfigurationKeyName("port")]
    public int Port { get; set; } = 8500;
    [ConfigurationKeyName("service")]
    public ServiceOptions ServiceOptions { get; set; } = new ServiceOptions();
}


public sealed class ServiceOptions
{
    [ConfigurationKeyName("name")]
    public string ServiceName { get; set; } = string.Empty;
    
    [ConfigurationKeyName("id")]
    public string ServiceId { get; set; } = string.Empty;
    
    [ConfigurationKeyName("address")]
    public string ServiceAddress { get; set; } = default!;
    
    [ConfigurationKeyName("port")]
    public int ServicePort { get; set; }
    
    [ConfigurationKeyName("healthcheckEndpoint")]
    public string HealthCheckEndpoint { get; set; } = "/health";
}