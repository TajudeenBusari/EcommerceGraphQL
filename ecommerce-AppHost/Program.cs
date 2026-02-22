//dotnet run --launch-profile "ecommerce-AppHost (http)"
var builder = DistributedApplication.CreateBuilder(args);

//RabbitMQ
// infrastructure, there is native support for rabbitmq
//https://aspire.dev/integrations/messaging/rabbitmq/
var rabbitMq = builder.AddRabbitMQ("rabbitmq", builder.AddParameter("guest", secret: true))
    .WithContainerName("rabbitmq")
    .WithManagementPlugin();

// Aspire native support for MongoDB: https://aspire.dev/integrations/databases/mongodb/
//1. MongoDB Product service
var mongoProduct = builder.AddMongoDB("mongoProduct", null, builder.AddParameter("productUser"), builder.AddParameter("productPass123", secret: true))
    .WithInitFiles(@"C:\Users\tajudeen\MicroservicesWithGraphQl\common-utils\databases\productmongodb-init.js")
    .WithContainerName("mongoProduct")
    .WithMongoExpress()
    .WithLifetime(ContainerLifetime.Persistent);
var mongodbProduct = mongoProduct.AddDatabase("mongodbProduct", "productdb"); //TODO: rename variable to mongodbProduct and also in the program.cs

//2. MongoDB Inventory service
var mongoInventory = builder.AddMongoDB("mongoInventory", null, builder.AddParameter("inventoryUser"), builder.AddParameter("inventoryPass123", secret: true))
    .WithInitFiles(@"C:\Users\tajudeen\MicroservicesWithGraphQl\common-utils\databases\inventorymongodb-init.js")
    .WithContainerName("mongoInventory")
    .WithMongoExpress();
var mongodbInventory = mongoInventory.AddDatabase("mongodbInventory", "inventorydb");

//3. PostgreSQL Order service
var username = builder.AddParameter("orderuser", secret: true);
var password = builder.AddParameter("orderpassword", secret: true);
var postgresOrder = builder.AddPostgres("postgresOrder", username, password, 5431) //5432
    .WithInitFiles(@"C:\Users\tajudeen\MicroservicesWithGraphQl\common-utils\databases\orderpostgresdb-init.sql")
    .WithContainerName("postgresOrder")
    .WithPgAdmin(pgAdmin => pgAdmin.WithHostPort(5050));
var postgresdbOrder = postgresOrder
    .AddDatabase("postgresdbOrder", "orderdb");
    //.WithCreationScript(@"C:\Users\tajudeen\MicroservicesWithGraphQl\common-utils\databases\orderpostgresdb-init.sql"); //"postgresdbOrder",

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

//-----------------------//
// order-service
//-----------------------//
var orderService = builder.AddProject<Projects.order_service>("order-service")
    
    // Consul registration settings
    .WithEnvironment("Consul__ServiceOptions__ServiceName", "order-service")
    .WithEnvironment("Consul__ServiceOptions__ServiceAddress", "order-service")
    .WithEnvironment("Consul__ServiceOptions__ServicePort", "5143")
    .WithEnvironment("Consul__ServiceOptions__healthcheckEndpoint", "http://order-service:5143/health")
    .WithEnvironment("ConnectionStrings__consul", "http://consul:8500")
    
    // Infrastructure references
    .WithReference(postgresdbOrder)
    .WithReference(rabbitMq) //will be used later for event driven communication
    .WithReference(redis)
    
    // startup ordering
    .WaitFor(rabbitMq)
    .WaitFor(postgresdbOrder)
    .WaitFor(consul)
    .WaitFor(redis);

//----------------------//
// auth-service
//----------------------//
var authService = builder.AddProject<Projects.auth_service>("auth-service");

await builder.Build().RunAsync();