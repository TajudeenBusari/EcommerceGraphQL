// <copyright file = "ProductSubscriptionIntegrationTest.cs" company = "TJTECHY">
//     Copyright (c) TJTECHY.All rights reserved.
// EcommerceMicroservicesDotNet
// </copyright>

using common_utils.Shared.TestHelper;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Newtonsoft.Json;
using product_service.Models.dto;

using Xunit.Abstractions;

namespace TestProductService.Product_Service.IntegrationTests;


public class ProductSubscriptionIntegrationTest : IClassFixture<ProductServiceSystemFixture>
{
    private readonly ITestOutputHelper _output;
    private readonly ResourceHelper _resourceHelper;
    private readonly ProductServiceSystemFixture _fixture;

    public ProductSubscriptionIntegrationTest(ITestOutputHelper output, ProductServiceSystemFixture fixture)
    {
        _fixture = fixture;

        _output = output;
        _resourceHelper = new ResourceHelper(new HttpClient(), fixture.GraphQlEndpoint);
    }

    /// <summary>
    /// helper method to create GraphQL client with valid token
    /// and WebSocket configuration for subscription testing
    /// </summary>
    private GraphQLHttpClient CreateGraphQlClient()
    {
        var httpUri = new Uri(_fixture.GraphQlEndpoint);
        var wsUri = new UriBuilder(httpUri)
        {
            Scheme = httpUri.Scheme == "https" ? "wss" : "ws"
        }.Uri;
        _output.WriteLine("=========HTTP URI:============== " + httpUri);
        _output.WriteLine("=========WebSocket URI:========= " + wsUri);

        var options = new GraphQLHttpClientOptions
        {
            EndPoint = httpUri,
            WebSocketEndPoint = wsUri,
            UseWebSocketForQueriesAndMutations = false,
        };
        return new GraphQLHttpClient(options, new NewtonsoftJsonSerializer());
    }
    /// <summary>
    /// productAdded subscription response model
    /// </summary>
    public class AddedProductResponse
    {
        [JsonProperty("productAdded")]
        public ProductDto? ProductAdded { get; set; }
    }

    /// <summary>
    /// productUpdated subscription response model
    /// </summary>
    public class UpdatedProductResponse
    {
        [JsonProperty("productUpdated")]
        public ProductDto? ProductUpdated { get; set; }
    }

    public class DeletedProductResponse
    {
        [JsonProperty("productDeleted")]
        public ProductDto? ProductDeleted { get; set; }
    }

    /// <summary>
    /// Test that when a new product is added, the productAdded subscription
    /// receives the correct notification with the new product details.
    /// </summary>
    [Fact]
    public async Task TestAddProductSubscription_ShouldReceiveNotification()
    {
        //Arrange
        using var graphQlClient = CreateGraphQlClient();

        const string subscription = """
                                    subscription {
                                      productAdded {
                                        id
                                        description
                                        category
                                        quantity
                                        price
                                        createdAt
                                        updatedAt
                                        name
                                        initialStock
                                      }
                                    }
                                    """;
        //subscribe first before triggering the mutation
        var subscriptionTask = GraphQlSubsHelper.SubscriptionResultAsync<AddedProductResponse, ProductDto>
            (graphQlClient, subscription, response => response.ProductAdded, _output, timeoutMilliseconds: 5000);

        await Task.Delay(1000); //Small delay to ensure subscription is established before triggering the mutation

        //Trigger the add product
        var productCreateDto = Helper.GetSampleProductCreateDto();
        var createResult = await _resourceHelper.CreateProductAsync(productCreateDto);

        //extract the productDto from the created result
        var productDto = createResult.data;
        _output.WriteLine("======PRODUCT ADDED=======: " + productDto?.ToString());
        Assert.NotNull(createResult);
        Assert.NotNull(createResult.data);

        //Wait for the subscription to receive the notification
        var receivedProduct = await subscriptionTask;

        //Assert
        Assert.NotNull(receivedProduct);
        Assert.Equal(createResult.data.Id, receivedProduct.Id);
        Assert.Equal(createResult.data.Name, receivedProduct.Name);
        Assert.Equal(createResult.data.Description, receivedProduct.Description);
        Assert.Equal(createResult.data.Price, receivedProduct.Price);
        Assert.Equal(createResult.data.Quantity, receivedProduct.Quantity);
        Assert.Equal(createResult.data.Category, receivedProduct.Category);
    }

    /// <summary>
    /// Test that when a product is updated, the productUpdated subscription
    /// </summary>
    [Fact]
    public async Task TestUpdateProductSubscription_ShouldReceiveNotification()
    {
        //Arrange
        using var graphQlClient = CreateGraphQlClient();

        const string subscription = """
                                    subscription {
                                      productUpdated {
                                        id
                                        description
                                        category
                                        quantity
                                        price
                                        createdAt
                                        updatedAt
                                        name
                                        initialStock
                                      }
                                    }
                                    """;
        //subscribe first before triggering the mutation
        var subscriptionTask = GraphQlSubsHelper.SubscriptionResultAsync<UpdatedProductResponse, ProductDto>
            (graphQlClient, subscription, response => response.ProductUpdated, _output, timeoutMilliseconds: 5000);

        await Task.Delay(1000); //Small delay to ensure subscription is established before triggering the mutation

        //Trigger the update product
        var productCreateDto = Helper.GetSampleProductCreateDto();
        var createResult = await _resourceHelper.CreateProductAsync(productCreateDto);

        //extract the productDto from the created result
        var productDto = createResult.data;
        _output.WriteLine("======PRODUCT CREATED=======: " + productDto?.ToString());
        Assert.NotNull(createResult);
        Assert.NotNull(createResult.data);

        //Now trigger the update mutation to update the product's name and price
        var updatedName = productDto?.Name + " - Updated";


        var productUpdateDto = new ProductUpdateDto(
            updatedName,
            productDto?.Description,
            productDto?.Price,
            productDto?.InitialStock,
            productDto?.Quantity,
            productDto?.Category
            );
        {

        }
        ;

        var updateResult = await _resourceHelper.UpdateProductAsync(productDto.Id, productUpdateDto);

        Assert.NotNull(updateResult);
        Assert.NotNull(updateResult.data);

        //Wait for the subscription to receive the notification
        var receivedProduct = await subscriptionTask;

        //Assert that we received the updated product details in the subscription notification
        Assert.NotNull(receivedProduct);
        Assert.Equal(updateResult.data.Id, receivedProduct.Id);
        Assert.Equal(updatedName, receivedProduct.Name);
        Assert.Equal(productDto.Description, receivedProduct.Description);
        Assert.Equal(productDto.Price, receivedProduct.Price);
        Assert.Equal(productDto.InitialStock, receivedProduct.InitialStock);
        Assert.Equal(productDto.Quantity, receivedProduct.Quantity);
        Assert.Equal(productDto.Category, receivedProduct.Category);
    }

    /// <summary>
    /// Test that when a product is deleted, the productDeleted subscription
    /// </summary>
    [Fact]
    public async Task TestDeleteProductSubscription_ShouldReceiveNotification()
    {
        using var graphQlClient = CreateGraphQlClient();
        const string subscription = """
                                    subscription {
                                      productDeleted {
                                        id
                                        description
                                        category
                                        quantity
                                        price
                                        createdAt
                                        updatedAt
                                        name
                                        initialStock
                                      }
                                    }
                                    """;
        //subscribe first before triggering the mutation
        var subscriptionTask = GraphQlSubsHelper.SubscriptionResultAsync<DeletedProductResponse, ProductDto>
            (graphQlClient, subscription, response => response.ProductDeleted, _output, timeoutMilliseconds: 5000);

       await Task.Delay(1000); //Small delay to ensure subscription is established before triggering the mutation

        //Trigger the add product
        var productCreateDto = Helper.GetSampleProductCreateDto();
        var createResult = await _resourceHelper.CreateProductAsync(productCreateDto);

        //extract the productDto from the created result
        var productDto = createResult.data;
        _output.WriteLine("======PRODUCT CREATED=======: " + productDto?.ToString());
        Assert.NotNull(createResult);
        Assert.NotNull(createResult.data);

        //Now trigger the delete mutation to delete the product
        var deleteResult = await _resourceHelper.DeleteProductAsync(productDto.Id);
        Assert.NotNull(deleteResult);
        Assert.NotNull(deleteResult.data);
        
        //Wait for the subscription to receive the notification
        var receivedProduct = await subscriptionTask;

        //Assert that we received the deleted product details in the subscription notification
        Assert.NotNull(receivedProduct);
        Assert.Equal(productDto.Id, receivedProduct.Id);
        Assert.Equal(productDto.Name, receivedProduct.Name);
        Assert.Equal(productDto.Description, receivedProduct.Description);
        Assert.Equal(productDto.Price, receivedProduct.Price);
        Assert.Equal(productDto.InitialStock, receivedProduct.InitialStock);
        Assert.Equal(productDto.Quantity, receivedProduct.Quantity);
        Assert.Equal(productDto.Category, receivedProduct.Category);
    }
}