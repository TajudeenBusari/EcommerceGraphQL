// <copyright file="ResourceHelper.cs" company="TJTECHY">
// Copyright (c) TJTECHY. All rights reserved.
//EcommerceMicroservicesDotNet
// </copyright>

using System.Net.Http.Headers;
using System.Net.Http.Json;
using common_utils.CommonTypes;
using common_utils.Shared.TestHelper;
using product_service.Models.dto;

namespace TestProductService.Product_Service.IntegrationTests;

public class ResourceHelper
{
    private readonly HttpClient _client;
    public ResourceHelper(HttpClient client, string baseUrl)
    {
        _client = client;
        _client.BaseAddress = new Uri(baseUrl);
    }
    
    private void SetAuthorizationHeader()
    {
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Auth.ValidToken());
    }
    
    /// <summary>
    /// Helper method to create product
    /// </summary>
    public async Task<ApiResult<ProductDto>> CreateProductAsync(ProductCreateDto productCreateDto)
    {
        SetAuthorizationHeader();
        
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
    /// Helper method to update product
    /// </summary>
    public async Task<ApiResult<ProductDto>> UpdateProductAsync(Guid id, ProductUpdateDto productUpdateDto)
    {
        SetAuthorizationHeader();
        
        const string mutation = """
                                mutation($id: UUID!, $obj: ProductUpdateDtoInput!) {
                                  UpdateProduct(id: $id, productUpdateDto: $obj) {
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
            variables = new { id, obj = productUpdateDto }
        };
        
        var httpResponse = await _client.PostAsJsonAsync("graphql/", graphQlRequest, CancellationToken.None);
        httpResponse.EnsureSuccessStatusCode();
        var responseContent = await httpResponse.Content.ReadAsStringAsync();
        var result = ResultHelper.ParseGraphQlResult<ProductDto>(responseContent, "UpdateProduct");
        return result ?? throw new Exception("Failed to deserialize API result.");
    }
    
    /// <summary>
    /// Helper method to delete product
    /// </summary>
    public async Task<ApiResult<ProductDto>> DeleteProductAsync(Guid id)
    {
        SetAuthorizationHeader();
        
        const string mutation = """
                                mutation($id: UUID!) {
                                  DeleteProduct(id: $id) {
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
            variables = new { id }
        };
        
        var httpResponse = await _client.PostAsJsonAsync("graphql/", graphQlRequest, CancellationToken.None);
        httpResponse.EnsureSuccessStatusCode();
        var responseContent = await httpResponse.Content.ReadAsStringAsync();
        var result = ResultHelper.ParseGraphQlResult<ProductDto>(responseContent, "DeleteProduct");
        return result ?? throw new Exception("Failed to deserialize API result.");
    }
}