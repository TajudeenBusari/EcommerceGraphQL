//dotnet run --launch-profile "ecommerce-AppHost (http)"
var builder = DistributedApplication.CreateBuilder(args);

//RabbitMQ
// infrastructure, there is native support for rabbitmq
//https://aspire.dev/integrations/messaging/rabbitmq/
//var rabbitmqUserName = builder.AddParameter("username", secret: true);
var rabbitmqPassword = builder.AddParameter("guest", secret: true);
var rabbitMq = builder.AddRabbitMQ("rabbitmq", rabbitmqPassword)
    .WithContainerName("rabbitmq")
    .WithManagementPlugin();

// Aspire native support for MongoDB: https://aspire.dev/integrations/databases/mongodb/
//1. MongoDB Product service
//admin
//password
var productUser = builder.AddParameter("productUser");
var productPass = builder.AddParameter("productPass123", secret: true);
var mongoProduct = builder.AddMongoDB("mongoProduct", null, productUser, productPass)
    .WithInitFiles(@"C:\Users\tajudeen\MicroservicesWithGraphQl\common-utils\databases\productmongodb-init.js")
    .WithContainerName("mongoProduct")
    .WithMongoExpress();
var mongodbProduct = mongoProduct.AddDatabase("mongodbProduct", "productdb"); //TODO: rename variable to mongodbProduct and also in the program.cs

//2. MongoDB Inventory service
var inventoryUser = builder.AddParameter("inventoryUser");
var inventoryPass = builder.AddParameter("inventoryPass123", secret: true);
var mongoInventory = builder.AddMongoDB("mongoInventory", null, inventoryUser, inventoryPass)
    .WithInitFiles(@"C:\Users\tajudeen\MicroservicesWithGraphQl\common-utils\databases\inventorymongodb-init.js")
    .WithContainerName("mongoInventory")
    .WithMongoExpress();
var mongodbInventory = mongoInventory.AddDatabase("mongodbInventory", "inventorydb");

// redis container, there is native support
//https://aspire.dev/integrations/caching/redis-distributed/
var redis = builder.AddRedis("redis")
    .WithContainerName("redis")
    .WithRedisInsight();

// add consul container no native support yet
var consul = builder.AddContainer("consul", "hashicorp/consul:latest")
    .WithHttpEndpoint(8500, 8500)
    .WithEnvironment("CONSUL_BIND_INTERFACE", "eth0") // required in containerized environments
    .WithArgs("agent", "-dev", "-client=0.0.0.0"); // dev mode for testing only

//----------------------//
    // product-service
//----------------------//
var productService = builder.AddProject<Projects.product_service>("product-service")
    
    // Consul registration settings
    .WithEnvironment("Consul__ServiceOptions__ServiceName", "product-service")
    .WithEnvironment("Consul__ServiceOptions__ServiceAddress", "product-service")
    .WithEnvironment("Consul__ServiceOptions__ServicePort", "5191")
    .WithEnvironment("Consul__ServiceOptions__healthcheckEndpoint", "http://product-service:5191/health")
    .WithEnvironment("ConnectionStrings__consul", "http://consul:8500")
    
    // MongoDB settings
    .WithEnvironment("MongoDBSettingsProduct__ProductCollectionName", "products")
    
    // Infrastructure references
    .WithReference(mongodbProduct)
    .WithReference(rabbitMq)
    .WithReference(redis)
    
    // startup ordering
    .WaitFor(rabbitMq)
    .WaitFor(mongodbProduct)
    .WaitFor(consul)
    .WaitFor(redis);

//----------------------//
// inventory-service
//----------------------//
var inventoryService = builder.AddProject<Projects.inventory_service>("inventory-service")
    
    // Consul registration settings
    //the Consul should be ConsulOptions???
    .WithEnvironment("Consul__ServiceOptions__ServiceName", "inventory-service")
    .WithEnvironment("Consul__ServiceOptions__ServiceAddress", "inventory-service")
    .WithEnvironment("Consul__ServiceOptions__ServicePort", "5063")
    .WithEnvironment("Consul__ServiceOptions__healthcheckEndpoint", "http://inventory-service:5063/health")
    .WithEnvironment("ConnectionStrings__consul", "http://consul:8500")
    
    // MongoDB settings
    .WithEnvironment("MongoDBSettingsInventory__InventoryCollectionName", "inventories")
    
    // Infrastructure references
    .WithReference(mongodbInventory)
    .WithReference(rabbitMq) //will be used later for event driven communication
    .WithReference(redis)
    
    // startup ordering
    .WaitFor(rabbitMq)
    .WaitFor(mongodbInventory)
    .WaitFor(consul)
    .WaitFor(redis);

//----------------------//
// auth-service
//----------------------//
var authService = builder.AddProject<Projects.auth_service>("auth-service");

await builder.Build().RunAsync();