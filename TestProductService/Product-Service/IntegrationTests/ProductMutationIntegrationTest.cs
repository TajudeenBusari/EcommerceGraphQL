// <copyright file = "ProductMutationIntegrationTest.cs" company = "TJTECHY">
//     Copyright (c) TJTECHY.All rights reserved.
// EcommerceMicroservicesDotNet
// </copyright>

using product_service.Models.dto;
using Xunit.Abstractions;

namespace TestProductService.Product_Service.IntegrationTests;

public class ProductMutationIntegrationTest : IClassFixture<CustomWebApplicationFactory>
{
    private readonly ITestOutputHelper _output;
    private readonly ResourceHelper _resourceHelper;
    
    
    public ProductMutationIntegrationTest(ITestOutputHelper output, CustomWebApplicationFactory factory)
    {
        _output = output;
        var client = factory.CreateClient();
        _resourceHelper = new ResourceHelper(client, "http://localhost:5191/");
    }

    /// <summary>
    /// Test add product successfully
    /// </summary>
    [Fact]
    public async Task AddProduct_ShouldReturnSuccess()
    {
        // Arrange
        var productCreateDto = Helper.GetSampleProductCreateDto();
        
        // Act
        var result = await _resourceHelper.CreateProductAsync(productCreateDto);
        
        // Assert
        _output.WriteLine("AddProduct_ShouldReturnSuccess: " + result.data);
        Assert.NotNull(result);
        Assert.True(result.flag);
        Assert.Equal(200, result.code);
        Assert.NotNull(result.data);
        Assert.Equal(productCreateDto.ProductName, result.data.Name);
        Assert.Equal(productCreateDto.ProductDescription, result.data.Description);
        Assert.Equal(productCreateDto.ProductPrice, result.data.Price);
        Assert.Equal(productCreateDto.ProductQuantity, result.data.Quantity);
        Assert.Equal(productCreateDto.ProductCategory, result.data.Category);
    }

    /// <summary>
    /// Test update product successfully
    /// </summary>
    [Fact]
    public async Task UpdateProduct_ShouldReturnSuccess()
    {
        // Arrange: First create a product
        var productCreateDto = Helper.GetSampleProductCreateDto();
        
        var result = await _resourceHelper.CreateProductAsync(productCreateDto);
        Assert.NotNull(result);
        Assert.NotNull(result.data);
        
        // Act: Update the product
        var updatedName = result.data.Name + " Updated";
        var updateDto = new ProductUpdateDto(
            updatedName,
             "Updated Product Description",
             99.99m,
            10,
            1001,
             result.data.Category
        );
        { };
        var updateResult = await _resourceHelper.UpdateProductAsync(result.data.Id, updateDto);
        
        // Assert
        _output.WriteLine("UpdateProduct_ShouldReturnSuccess: " + updateResult.data);
        Assert.NotNull(updateResult);
        Assert.True(updateResult.flag);
        Assert.Equal(200, updateResult.code);
        Assert.NotNull(updateResult.data);
        Assert.Equal(updatedName, updateResult.data.Name);
        Assert.Equal(updateDto.ProductDescription, updateResult.data.Description);
        Assert.Equal(updateDto.ProductPrice, updateResult.data.Price);
        Assert.Equal(updateDto.ProductQuantity, updateResult.data.Quantity);
        Assert.Equal(updateDto.ProductCategory, updateResult.data.Category);
    }
    
    /// <summary>
    /// Tests delete product successfully
    /// </summary>
    [Fact]
    public async Task DeleteProduct_ShouldReturnSuccess()
    {
        // Arrange: First create a product
        var productCreateDto = Helper.GetSampleProductCreateDto();
        
        var result = await _resourceHelper.CreateProductAsync(productCreateDto);
        Assert.NotNull(result);
        Assert.NotNull(result.data);
        
        // Act: Delete the product
        var deleteResult = await _resourceHelper.DeleteProductAsync(result.data.Id);
        
        // Assert
        _output.WriteLine("DeleteProduct_ShouldReturnSuccess: " + deleteResult.data);
        Assert.NotNull(deleteResult);
        Assert.True(deleteResult.flag);
        Assert.Equal(200, deleteResult.code);
        Assert.NotNull(deleteResult.data);
        Assert.Equal(result.data.Id, deleteResult.data.Id);
    }
}