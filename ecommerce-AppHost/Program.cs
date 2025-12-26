//dotnet run --launch-profile "ecommerce-AppHost (http)"
var builder = DistributedApplication.CreateBuilder(args);

// infrastructure, there is native support for rabbitmq
//https://aspire.dev/integrations/messaging/rabbitmq/
//var rabbitmqUserName = builder.AddParameter("username", secret: true);
var rabbitmqPassword = builder.AddParameter("guest", secret: true);
var rabbitMq = builder.AddRabbitMQ("rabbitmq", rabbitmqPassword)
    .WithContainerName("rabbitmq")
    .WithManagementPlugin();

//MongoDB
// Aspire native support for MongoDB: https://aspire.dev/integrations/databases/mongodb/
//admin
//password
var productUser = builder.AddParameter("productUser");
var productPass = builder.AddParameter("productPass123", secret: true);
var mongo = builder.AddMongoDB("mongo", null, productUser, productPass)
    .WithInitFiles(@"C:\Users\tajudeen\MicroservicesWithGraphQl\common-utils\databases\productmongodb-init.js")
    .WithContainerName("mongo")
    .WithMongoExpress();

var mongodb = mongo.AddDatabase("mongodb", "productdb");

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
    // services
//----------------------//
var productService = builder.AddProject<Projects.product_service>("product-service")
    
    // Consul registration settings
    .WithEnvironment("Consul__ServiceOptions__ServiceName", "product-service")
    .WithEnvironment("Consul__ServiceOptions__ServiceAddress", "product-service")
    .WithEnvironment("Consul__ServiceOptions__ServicePort", "5191")
    .WithEnvironment("Consul__ServiceOptions__healthcheckEndpoint", "http://product-service:5191/health")
    .WithEnvironment("ConnectionStrings__consul", "http://consul:8500")
    
    // MongoDB settings
    .WithEnvironment("MongoDBSettings__ProductCollectionName", "products")
    
    // Infrastructure references
    .WithReference(mongodb)
    .WithReference(rabbitMq)
    .WithReference(redis)
    
    // startup ordering
    .WaitFor(rabbitMq)
    .WaitFor(mongodb)
    .WaitFor(consul)
    .WaitFor(redis);

await builder.Build().RunAsync();