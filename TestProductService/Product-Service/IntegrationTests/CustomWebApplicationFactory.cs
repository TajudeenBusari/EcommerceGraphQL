// <copyright file="CustomWebApplicationFactory.cs" company="TJTECHY">
// Copyright (c) TJTECHY. All rights reserved.
//EcommerceMicroservicesDotNet
// </copyright>

using Consul;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;
using Steeltoe.Common.Discovery;
using Testcontainers.MongoDb;
using Testcontainers.RabbitMq;
using Testcontainers.Redis;

namespace TestProductService.Product_Service.IntegrationTests;

/// <summary>
/// In the class, Consul is removed because it is not required for the product service integration tests.
/// If needed, it can be added back by uncommenting the relevant lines and adding the necessary using directives.
/// Keep the CustomWebApplicationFactory as a concrete class and not abstract to ensure that the test framework can instantiate it properly.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    //Documentation: https://testcontainers.com/modules/
    //browse each module (MongoDB, Redis, RabbitMQ, Consul) for more details and configuration options
    private IConnectionMultiplexer Connection { get; set; } = null!;
   
    private readonly MongoDbContainer _mongoDbContainer = new MongoDbBuilder("mongo:7.0")
        .WithUsername("testuser")
        .WithPassword("testpassword")
        
        .Build();
    private readonly RedisContainer _redisContainer = new RedisBuilder("redis:7.0").Build();
    private readonly RabbitMqContainer _rabbitMqContainer = new RabbitMqBuilder("rabbitmq:3-management")
        .WithUsername("guest")
        .WithPassword("guest")
        .Build();
    //private readonly ConsulContainer _consulContainer = new ConsulBuilder("consul:latest").Build();
    
    public async Task InitializeAsync()
    {
        await _mongoDbContainer.StartAsync();
        await _redisContainer.StartAsync();
        await _rabbitMqContainer.StartAsync();
        Connection = await ConnectionMultiplexer.ConnectAsync($"{_redisContainer.GetConnectionString()},abortConnect=false");
        Console.WriteLine(Connection);
        
        //await _consulContainer.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        await _mongoDbContainer.DisposeAsync();
        await _redisContainer.DisposeAsync();
        await _rabbitMqContainer.DisposeAsync();
        //await _consulContainer.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        
        builder.UseEnvironment("Testing");
        
        //log redis connection details for debugging
        var redisHost = _redisContainer.Hostname;
        var redisPort = _redisContainer.GetMappedPublicPort(6379);
        Console.WriteLine($"Redis Container - Host: {redisHost}, Port: {redisPort}");
        builder.ConfigureAppConfiguration((context, config) =>
        {

            // Override configuration with test container connection details
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                //NOTE: must match the key name in program.cs for the configuration binding to work correctly
                ["MongoDBSettingsProduct:Host"] = _mongoDbContainer.Hostname,
                ["MongoDBSettingsProduct:Port"] = _mongoDbContainer.GetMappedPublicPort(27017).ToString(),
                ["MongoDBSettingsProduct:Username"] = "testuser",
                ["MongoDBSettingsProduct:Password"] = "testpassword",
                ["MongoDBSettingsProduct:DatabaseName"] = "TestProductDb",
                ["MongoDBSettingsProduct:AuthSource"] = "admin",
                ["MongoDBSettingsProduct:ProductsCollectionName"] = "Products",
                ["Redis:Host"] = _redisContainer.Hostname,
                ["Redis:Port"] = _redisContainer.GetMappedPublicPort(6379).ToString(),
                ["RabbitMq:HostName"] = _rabbitMqContainer.Hostname,
                ["RabbitMq:Port"] = _rabbitMqContainer.GetMappedPublicPort(5672).ToString(),
                    ["RabbitMq:UserName"] = "guest",
                    ["RabbitMq:Password"] = "guest",
                    
                //["Consul:Host"] = _consulContainer.Hostname,
                //["Consul:Port"] = _consulContainer.GetMappedPublicPort(8500).ToString()
            });
        });

        builder.ConfigureServices(services =>
        {
            //Remove All IConsulClient
            services.RemoveAll<IConsulClient>();
            //Remove Steeltoe Discovery Abstractions
            services.RemoveAll<IDiscoveryClient>();
            services.RemoveAll<Steeltoe.Discovery.Consul.ConsulDiscoveryClient>();
            
            //Remove any hosted services related to Consul registration if they exist
            var consultHostedServices = services
                .Where(d => 
                    d.ServiceType == typeof(IHostedService) &&
                             d.ImplementationType != null &&
                    d.ImplementationType.FullName != null &&
                    d.ImplementationType.FullName.Contains("Consul")).ToList();
            foreach (var descriptor in consultHostedServices)
            {
                services.Remove(descriptor);
            }
            
            //Register a No-Op discovery client so anything depending on IDiscoveryClient doesn't break. This is optional and can be removed if not needed.
            services.AddSingleton<IDiscoveryClient, NoOpDiscoveryClient>();
        });
    }
}

public sealed class NoOpDiscoveryClient: IDiscoveryClient
{
    public IServiceInstance? GetLocalServiceInstance() => null;
    
    public Task<ISet<string>> GetServiceIdsAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult<ISet<string>>(new HashSet<string>());
    }

    public Task<IList<IServiceInstance>> GetInstancesAsync(string serviceId, CancellationToken cancellationToken)
    {
        return Task.FromResult<IList<IServiceInstance>>(new List<IServiceInstance>());
    }

    public Task ShutdownAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public string Description => "No-Op Discovery Client for testing purposes";
}