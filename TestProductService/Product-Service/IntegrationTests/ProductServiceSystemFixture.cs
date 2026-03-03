// <copyright file="ProductServiceSystemFixture.cs" company="TJTECHY">
// Copyright (c) TJTECHY. All rights reserved.
//EcommerceMicroservicesDotNet
// </copyright>

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;

namespace TestProductService.Product_Service.IntegrationTests;

public class ProductServiceSystemFixture : IAsyncLifetime
{
    private readonly INetwork _network;
    private readonly IContainer _mongodbContainer;
    private readonly IContainer _redisContainer;
    private readonly IContainer _rabbitMqContainer;
    private readonly IContainer _consulContainer;
    private readonly IContainer _productServiceContainer;
    private readonly IFutureDockerImage _image;
    
    public string GraphQlEndpoint { get; private set; } = null!;

    public ProductServiceSystemFixture()
    {
        var projectRoot = @"C:/Users/tajudeen/MicroservicesWithGraphQl";
        var dockerfilePath = Path.Combine(projectRoot, "product-service");
        
        //create the network for all containers to communicate
        _network = new NetworkBuilder()
            .WithName($"product-test-{Guid.NewGuid():N}")
            .Build();
        
        //MongoDb
        _mongodbContainer = new ContainerBuilder("mongo:7.0")
            .WithEnvironment("MONGO_INITDB_ROOT_USERNAME", "testuser")
            .WithEnvironment("MONGO_INITDB_ROOT_PASSWORD", "testpassword")
            .WithNetworkAliases("mongo")
            .WithNetwork(_network)
            .WithWaitStrategy(Wait
                .ForUnixContainer()
                .UntilInternalTcpPortIsAvailable(27017))
            .Build();
        
        //Consul
        _consulContainer = new ContainerBuilder("hashicorp/consul:latest")
            .WithCommand("agent", "-dev", "-client=0.0.0.0")
            .WithNetworkAliases("consul")
            .WithEnvironment("CONSUL_BIND_INTERFACE", "eth0") // required in containerized environments
            .WithNetwork(_network)
            .WithWaitStrategy(Wait
                .ForUnixContainer()
                .UntilInternalTcpPortIsAvailable(8500))
            .Build();
        
        //Redis
        _redisContainer = new ContainerBuilder("redis:7.0")
            .WithNetworkAliases("redis")
            .WithNetwork(_network)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(6379))
            .Build();
        //RabbitMQ
        _rabbitMqContainer = new ContainerBuilder("rabbitmq:3-management")
            .WithNetworkAliases("rabbitmq")
            .WithNetwork(_network)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(5672))
            .Build();
        
        //build product-service image
        _image = new ImageFromDockerfileBuilder()
            .WithName("product-service:test")
            .WithDockerfileDirectory(@"C:/Users/tajudeen/MicroservicesWithGraphQl")
            .WithDockerfile("product-service/Dockerfile")
            .Build();
        //_image.CreateAsync();
        
        //Product Service
        _productServiceContainer = new ContainerBuilder(_image)
            .WithNetwork(_network)
            .WithPortBinding(8080, true)
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Testing")
            
            //MongoDb configuration
            .WithEnvironment("MongoDBSettingsProduct__Host", "mongo")
            .WithEnvironment("MongoDBSettingsProduct__Port", "27017")
            .WithEnvironment("MongoDBSettingsProduct__DatabaseName", "TestProductDb")
            .WithEnvironment("MongoDBSettingsProduct__Username", "testuser")
            .WithEnvironment("MongoDBSettingsProduct__Password", "testpassword")
            .WithEnvironment("MongoDBSettingsProduct__AuthSource", "admin")
            .WithEnvironment("MongoDBSettingsProduct__ProductsCollectionName", "Products")
            //Redis configuration
            .WithEnvironment("Redis__Host", "redis")
            .WithEnvironment("Redis__Port", "6379")
            //RabbitMQ configuration
            .WithEnvironment("RabbitMQ__HostName", "rabbitmq")
            .WithEnvironment("RabbitMQ__Port", "5672")
            .WithEnvironment("RabbitMQ__Username", "guest")
            .WithEnvironment("RabbitMQ__Password", "guest")
            //Consul configuration (if needed in the future)
            .WithEnvironment("consul__host", "consul")
            .WithEnvironment("consul__port", "8500")
            
            .WithWaitStrategy(Wait.ForUnixContainer()
                .UntilInternalTcpPortIsAvailable(8080))
            .Build();
    }
    
    public async Task InitializeAsync()
    {
        //create network first
        await _network.CreateAsync();
        await _image.CreateAsync();
        
        //start dependent services first
        await _mongodbContainer.StartAsync();
        await _redisContainer.StartAsync();
        await _rabbitMqContainer.StartAsync();
        await _consulContainer.StartAsync();
        
        //then start the product service container
        await _productServiceContainer.StartAsync();
        
        //get the mapped port for GraphQL endpoint
        var mappedPort = _productServiceContainer.GetMappedPublicPort(8080);
        GraphQlEndpoint = $"http://localhost:{mappedPort}/graphql";
    }

    public async Task DisposeAsync()
    {
        await _productServiceContainer.DisposeAsync();
        await _rabbitMqContainer.DisposeAsync();
        await _redisContainer.DisposeAsync();
        await _mongodbContainer.DisposeAsync();
        await _consulContainer.DisposeAsync();
        await _network.DisposeAsync();
        
        // Optionally, remove the built image after tests
        await _image.DeleteAsync();
    }
}