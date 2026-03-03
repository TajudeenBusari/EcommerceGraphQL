// <copyright file = "ProductQueryIntegrationTest.cs" company = "TJTECHY">
// Copyright (c) TJTECHY.All rights reserved.
// EcommerceMicroservicesDotNet
// </copyright>

using System.Net.Http.Headers;
using System.Net.Http.Json;
using common_utils.CommonTypes;
using common_utils.Shared.TestHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using product_service.Models.dto;
using Xunit.Abstractions;

namespace TestProductService.Product_Service.IntegrationTests;

public class ProductQueryIntegrationTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly ITestOutputHelper _output;
    private readonly HttpClient _client;

    public ProductQueryIntegrationTest(ITestOutputHelper output, CustomWebApplicationFactory factory)
    {
        _output = output;
        _client = factory.CreateClient();
        _client.BaseAddress = new Uri("http://localhost:5191/");
    }

    //private method to create resource with valid token
    private async Task<ApiResult<ProductDto>> CreateProductAsync(ProductCreateDto productCreateDto)
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Auth.ValidToken());
        
        const string mutation = """
                             mutation($obj: ProductCreateDtoInput!) {
                               AddProduct(productCreateDto: $obj) {
                                 data {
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
                                 flag
                                 code
                                 message
                               }
                             }
                             """;
        var graphQlRequest = new
        {
            query = mutation,
            variables = new { obj = productCreateDto }
        };
        
        var httpResponse = await _client.PostAsJsonAsync("graphql/", graphQlRequest, CancellationToken.None);
        httpResponse.EnsureSuccessStatusCode();
        var responseContent = await httpResponse.Content.ReadAsStringAsync();
        var result = ResultHelper.ParseGraphQlResult<ProductDto>(responseContent, "AddProduct");
        return result ?? throw new Exception("Failed to deserialize API result.");
    }
    
    
    /// <summary>
    /// Tests the GetProducts query
    /// </summary>
    [Fact]
    public async Task GetProducts_Authorized_ReturnsSuccess()
    {
        var product = await CreateProductAsync(Helper.GetSampleProductCreateDto());
        var id = product.data?.Id;
        //Arrange
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Auth.ValidToken());
        
        const string query = """
                             query {
                               GetAllProductsByFindSync {
                                 data {
                                   createdAt
                                   updatedAt
                                   id
                                   name
                                   initialStock
                                 }
                                 code
                                 message
                               }
                             }
                             """;
        var graphQlRequest = new
        {
           query
        };
        
        //Act
        var httpResponse = await _client.PostAsJsonAsync("graphql/", graphQlRequest, CancellationToken.None);
        
        //Assert
        httpResponse.EnsureSuccessStatusCode();
        var responseContent = await httpResponse.Content.ReadAsStringAsync();
        _output.WriteLine("===Response Content{0}=====", JToken.Parse(responseContent).ToString(Formatting.Indented));
    }
    
    /// <summary>
    /// Tests the GetProducts query without authorization, should return unauthorized error
    /// </summary>
    [Fact]
    public async Task GetProducts_UnAuthorized_ReturnsUnauthorized()
    {
        //Arrange
        const string query = """
                             query {
                               GetAllProductsByFindSync {
                                 data {
                                   createdAt
                                   updatedAt
                                   id
                                   name
                                   initialStock
                                 }
                                 code
                                 message
                               }
                             }
                             """;
        var graphQlRequest = new
        {
            query
        };
        
        //Act
        var httpResponse = await _client.PostAsJsonAsync("graphql/", graphQlRequest, CancellationToken.None);
        //Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, httpResponse.StatusCode);
        var responseContent = await httpResponse.Content.ReadAsStringAsync();
        var errors = JObject.Parse(responseContent)["errors"];
        _output.WriteLine(errors?.ToString());
        Assert.NotNull(errors);
        Assert.Equal("AUTH_NOT_AUTHENTICATED", errors[0]?["extensions"]?["code"]?.ToString());
        Assert.Equal("AUTH_NOT_AUTHENTICATED", errors[0]?["extensions"]?["errorType"]?.ToString());
        Assert.Equal(401, errors[0]?["extensions"]?["httpStatus"]?.ToObject<int>());
        Assert.Equal("Authentication is required to access this resource.", errors[0]?["message"]?.ToString());
    }

    /// <summary>
    /// Tests the GetProductById
    /// </summary>
    [Fact]
    public async Task GetProduct_Authorized_ReturnsSuccess()
    {
        //Arrange
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Auth.ValidToken());
        var product = await CreateProductAsync(Helper.GetSampleProductCreateDto());
        var id = product.data?.Id;
        
        const string query = """
                             query($id: UUID!) {
                               GetProductById(id: $id) {
                                 data {
                                   createdAt
                                   updatedAt
                                   id
                                   name
                                   initialStock
                                 }
                                 code
                                 message
                               }
                             }
                             """;
        var graphQlRequest = new
        {
            query,
            variables = new { id }
        };
        
        //Act
        var httpResponse = await _client.PostAsJsonAsync("graphql/", graphQlRequest, CancellationToken.None);
        httpResponse.EnsureSuccessStatusCode();
        var responseContent = await httpResponse.Content.ReadAsStringAsync();
        _output.WriteLine("===Response Content{0}=====", JToken.Parse(responseContent).ToString(Formatting.Indented));
        //Assert
    }
    
}