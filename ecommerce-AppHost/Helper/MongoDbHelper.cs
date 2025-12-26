// <copyright file="MongoDbHelper.cs" company="TJTECHY">
// Copyright (c) TJTECHY. All rights reserved.
//EcommerceMicroservicesDotNet
// </copyright>


namespace ecommerce_AppHost.Helper;

/*public static class MongoDbHelper
{
    public static IResourceBuilder<MongoDBServerResource> CreateMongoWithInitScript(
        this IDistributedApplicationBuilder builder,
        string resourceName = "mongo")
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(resourceName);

        var baseDir = AppContext.BaseDirectory;
        var solutionRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", ".."));
        var initScriptPath = Path.Combine(solutionRoot, "common-utils", "databases", "productmongodb-init.js");

        if (!File.Exists(initScriptPath))
        {
            Console.WriteLine($"MongoDB init script not found at path: {initScriptPath}");
            throw new FileNotFoundException("MongoDB init script not found.", initScriptPath);
        }
        
        Console.WriteLine($"[MongoDbHelper] Solution root: {solutionRoot}.");
        Console.WriteLine($"Source path for MongoDB init script: {initScriptPath}");
        var mongoUser = Environment.GetEnvironmentVariable("MONGO_INITDB_ROOT_USERNAME") ?? "admin";
        var mongoPass = Environment.GetEnvironmentVariable("MONGO_INITDB_ROOT_PASSWORD") ?? "password";
        Console.WriteLine(mongoUser);
        Console.WriteLine(mongoPass);
        var mongoBuilder =
                builder.AddMongoDB(resourceName)
                    .WithImage("mongo:7.0")
                    .WithContainerName("mongo")
                    .WithEnvironment("MONGO_INITDB_ROOT_USERNAME", mongoUser)
                    .WithEnvironment("MONGO_INITDB_ROOT_PASSWORD", mongoPass)
                    .WithEnvironment("MONGO_INITDB_DATABASE", "productdb")
                    .WithBindMount(
                        source: initScriptPath,
                        target: "/docker-entrypoint-initdb.d/init-mongo.js",
                        isReadOnly: true)
                    .WithVolume("mongodb-data", "/data/db")
                .WithDataVolume();

            //now set connection properties
        mongoBuilder
                .WithConnectionProperty("username", mongoUser)
                .WithConnectionProperty("password", mongoPass)
                .WithConnectionProperty("authSource", "admin")
                .WithConnectionProperty("database", "productdb")
                .WithConnectionProperty("authMechanism", "SCRAM-SHA-1");
        return mongoBuilder;
    }
}*/