// <copyright file="QueryTest"
//Author="tjtechy">
//EcommerceMicroservicesDotNet
//Copyright (C) TJTECHY
//</copyright>


using common_utils.CommonTypes;
using HotChocolate;
using Microsoft.Extensions.Logging;
using Moq;
using product_service.GraphQL.GraphQLQuery;
using product_service.Mapper;
using product_service.Models;
using product_service.Models.dto;
using product_service.Service;

namespace TestProductService.Product_Service.UnitTests;

public class QueryTest
{
    private readonly Mock<IProductService> _productServiceMock;
    //WE USE THE REAL MAPPER INSTEAD OF MOCKING IT
    private readonly ProductMapper _productMapper;
    private readonly Mock<ILogger<Query>> _loggerMock;
    private readonly Query _systemUnderTest;
    private readonly List<Product> _products;
    
    public QueryTest()
    {
        _productServiceMock = new Mock<IProductService>();
        //WE USE THE REAL MAPPER INSTEAD OF MOCKING IT
        _productMapper = new ProductMapper();
        _loggerMock = new Mock<ILogger<Query>>();
        _systemUnderTest = new Query(_loggerMock.Object, _productServiceMock.Object, _productMapper);
        
        //Sample products for testing
        _products = new List<Product>()
        {
            new Product()
            {
                Id = Guid.NewGuid(),
                ProductName = "Test Product 1",
                ProductDescription = "Test Product 1",
                ProductPrice = 10.0m,
                ProductQuantity = 100,
                ProductCategory = "Toys",
                InitialStock = 1000,
                ManufacturedDate =  DateTime.Now,
                ExpiryDate = DateTime.Now.AddYears(1),
                UpdatedAt =  DateTime.Now,
            },
            new Product()
            {
                Id =  Guid.NewGuid(),
                ProductName = "Test Product 2",
                ProductDescription = "Test Product 2",
                ProductPrice = 10.0m,
                ProductQuantity = 200,
                ProductCategory = "Electronics",
                InitialStock = 2000,
                ManufacturedDate =  DateTime.Now,
                ExpiryDate = DateTime.Now.AddYears(2),
                UpdatedAt =  DateTime.Now,
            },
            
        };

    }

    /// <summary>
    /// Test for GetAllProducts method
    /// </summary>
    [Fact]
    public async Task TestGetAllProducts_ReturnsAllProducts()
    {
        // Arrange
        _productServiceMock.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_products);
        
        //Act
        var result = await _systemUnderTest.GetAllProducts();
        
        //Assert
        Assert.NotNull(result);
        var data = Assert.IsType<ApiResult<IEnumerable<ProductDto>>>(result);
        Assert.True(data.flag);
        Assert.Equal(2, data.data?.Count());
        Assert.Equal(200, data.code);
        Assert.Equal("Products retrieved successfully", data.message);
    }

    /// <summary>
    /// Test for GetProductsByFindSync method
    /// </summary>
    [Fact]
    public async Task TestGetProductsUsingFindSync_ReturnsAllProduct()
    {
        _productServiceMock.Setup(s => s.GetAllByFindSyncAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_products);
        //Act
        var result = await _systemUnderTest.GetAllProductsUsingFindSync();
        //Assert
        Assert.NotNull(result);
        var data = Assert.IsType<ApiResult<IEnumerable<ProductDto>>>(result);
        Assert.True(data.flag);
        Assert.Equal(2, data.data?.Count());
        Assert.Equal(200, data.code);
        Assert.Equal("Products retrieved successfully using FindSync", data.message);
    }

    /// <summary>
    ///Tests for GetProductById method
    /// </summary>
    [Fact]
    public async Task TestGetProductById_ReturnsProduct()
    {
        _productServiceMock.Setup(s => s.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(_products[0]);
        //Act
        var result = await _systemUnderTest.GetProductById(_products[0].Id);
        //Assert
        Assert.NotNull(result);
        var data = Assert.IsType<ApiResult<ProductDto>>(result);
        Assert.True(data.flag);
        Assert.Equal(200, data.code);
        Assert.Equal("Product retrieved successfully", data.message);
        Assert.Equal(_products[0].Id, data.data?.Id);
    }

    /// <summary>
    /// Tests for GetProductById method when product is not found
    /// </summary>
    [Fact]
    public async Task TestGetProductById_ProductNotFound_ThrowsGraphQLException()
    {
        var nonExistentProductId = Guid.NewGuid();
        _productServiceMock.Setup(s => s.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage($"Product with ID {nonExistentProductId} was not found")
                    .SetCode("NOT_FOUND")
                    .Build()));
        //Act & Assert
        var exception = await Assert.ThrowsAsync<GraphQLException>(() => _systemUnderTest.GetProductById(nonExistentProductId));
        Assert.Contains("was not found", exception.Message);
    }
}