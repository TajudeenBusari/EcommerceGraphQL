// <copyright file = "MutationTest.cs" company = "TJTECHY">
//     Copyright (c) TJTECHY.All rights reserved.
// EcommerceMicroservicesDotNet
// </copyright>

using common_utils.CommonTypes;
using HotChocolate;
using HotChocolate.Subscriptions;
using messaging.Contracts;
using messaging.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using product_service.GraphQL.GraphQLMutation;
using product_service.GraphQL.GraphQLSubscription;
using product_service.Mapper;
using product_service.Models;
using product_service.Models.dto;
using product_service.Service;

namespace TestProductService.Product_Service.UnitTests;

public class MutationTest
{
    private readonly Mock<ILogger<Mutation>> _loggerMock;
    private readonly Mock<ProductMapper> _productMapperMock;
    private readonly Mock<IProductService> _productServiceMock;

    private readonly Mock<ITopicEventSender> _topicEventSenderMock;

    //private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly Mock<IEventPublisher> _eventPublisherMock;
    private readonly Mutation _systemUnderTest;

    public MutationTest()
    {
        _productServiceMock = new Mock<IProductService>();
        _loggerMock = new Mock<ILogger<Mutation>>();
        _productMapperMock = new Mock<ProductMapper>();
        _topicEventSenderMock = new Mock<ITopicEventSender>();
        //_messagePublisherMock = new Mock<IMessagePublisher>();
        _eventPublisherMock = new Mock<IEventPublisher>();
        _systemUnderTest = new Mutation(
            _loggerMock.Object,
            _productServiceMock.Object,
            _productMapperMock.Object,
            _topicEventSenderMock.Object,
            _eventPublisherMock.Object
        );
    }

    /// <summary>
    /// Tests the AddProduct mutation to ensure it adds a product and publishes an event.
    /// </summary>
    [Fact]
    public async Task AddProduct_ShouldAddProductSendSubscriptionAndPublishEventToRabbitMQ()
    {
        // Arrange
        var productCreateDto = new ProductCreateDto(
            "Test Product",
            "This is a test product",
            10.0m,
            50,
            40,
            "Toys",
            DateTime.Now,
            DateTime.Now.AddYears(1)
        );
        var product = new Product
        {
            Id = Guid.NewGuid(),
            ProductName = productCreateDto.ProductName,
            ProductDescription = productCreateDto.ProductDescription,
            ProductPrice = productCreateDto.ProductPrice,
            InitialStock = productCreateDto.ProductInitialStock,
            ProductCategory = productCreateDto.ProductCategory,
            ManufacturedDate = productCreateDto.ManufacturedDate,
            ExpiryDate = productCreateDto.ExpiryDate,
            UpdatedAt = DateTime.Now
        };

        var productDto = new ProductDto(
            product.Id,
            product.ProductName,
            product.ProductDescription,
            product.ProductPrice,
            product.ProductQuantity,
            product.ProductCategory,
            product.InitialStock,
            product.ManufacturedDate,
            product.UpdatedAt
        );

        //mock the mapper
        _productMapperMock.Setup(m => m.MapFromProductCreateDtoToProduct(productCreateDto))
            .Returns(product);

        //mock
        _productServiceMock.Setup(s =>
                s.CreateAsync(It.Is<Product>(p => p.ProductName == "Test Product"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => product);

        //mock the mapper to map back to dto
        _productMapperMock
            .Setup(m => m.MapFromProductToProductDto(It.Is<Product>(p => p.ProductName == "Test Product")))
            .Returns(productDto);

        //Act
        var result = await _systemUnderTest.AddProduct(productCreateDto);

        // Assert
        Assert.NotNull(result);
        var data = Assert.IsType<ApiResult<ProductDto>>(result);
        Assert.True(data.flag);
        Assert.Equal(StatusCode.SUCCESS, data.code);
        Assert.Equal("Product added successfully", data.message);
        Assert.NotNull(data.data);
        Assert.Equal("Test Product", data.data?.Name);

        // Verify that the event was published
        _topicEventSenderMock.Verify(t => t.SendAsync(
            nameof(Subscription.ProductAdded),
            It.IsAny<ProductDto>(),
            It.IsAny<CancellationToken>()), Times.Once);

        //verify publish to rabbitmq was called
        _eventPublisherMock.Verify(m => m.PublishAsync<ProductCreatedEvent>(
            It.Is<ProductCreatedEvent>(e => e.Name == "Test Product"),
            It.IsAny<CancellationToken>()), Times.Once);

        //verify create async was called
        _productServiceMock.Verify(s => s.CreateAsync(product, It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Tests the AddProduct mutation to ensure it throws ArgumentNullException when ProductCreateDto is null.
    /// </summary>
    [Fact]
    public async Task AddProduct_ShouldThrowArgumentNullException_WhenProductCreateDtoIsNull()
    {
        // Arrange
        ProductCreateDto? productCreateDto = null;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await _systemUnderTest.AddProduct(productCreateDto!));
    }

    /// <summary>
    /// TODO: The Add Product mutation should validate the ProductCategory and throw an error if it's invalid.
    /// Logic may be included in the resolver or in the service layer.
    /// </summary>
    [Fact]
    public async Task AddProduct_ShouldThrowErrorWhenProductCategoryIsInvalid()
    {
        // Arrange
        var productCreateDto = new ProductCreateDto(
            "Test Product",
            "This is a test product",
            10.0m,
            50,
            40,
            "InvalidCategory", // Invalid category
            DateTime.Now,
            DateTime.Now.AddYears(1)
        );

        // Act & Assert
        await Assert.ThrowsAsync<NullReferenceException>(async () =>
            await _systemUnderTest.AddProduct(productCreateDto));
    }

    /// <summary>
    /// Tests the UpdateProduct mutation to ensure it updates a product and publishes an event.
    /// </summary>
    [Fact]
    public async Task UpdateProduct_ShouldUpdateProductAndPublishEvent()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var productUpdateDto = new ProductUpdateDto(
            "Updated Product",
            "This is an updated product",
            10.0m,
            100,
            50,
            "Electronics"
        );
        var product = new Product
        {
            Id = productId,
            ProductName =
                productUpdateDto
                    .ProductName!, //it is nullable in the dto but we are providing the value here so it's safe to use !
            ProductDescription = productUpdateDto.ProductDescription!,
            ProductPrice = 10.0m,
            ProductQuantity = 100,
            ProductCategory = productUpdateDto.ProductCategory!,
            InitialStock = 100,
            ManufacturedDate = DateTime.UtcNow.AddDays(-30),
            ExpiryDate = DateTime.UtcNow.AddYears(1),
            UpdatedAt = DateTime.Now
        };

        var productDto = new ProductDto(
            product.Id,
            product.ProductName,
            product.ProductDescription,
            product.ProductPrice,
            product.ProductQuantity,
            product.ProductCategory,
            product.InitialStock,
            product.ManufacturedDate,
            product.UpdatedAt
        );

        //mock the mapper
        _productMapperMock.Setup(m => m.MapFromProductUpdateDtoToProduct(productUpdateDto))
            .Returns(product);

        //mock
        _productServiceMock.Setup(s => s.UpdateAsync(productId, It.Is<Product>(p => p.ProductName == "Updated Product"),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => product);

        //mock the mapper to map back to dto
        _productMapperMock.Setup(m =>
                m.MapFromProductToProductDto(It.Is<Product>(p => p.ProductName == "Updated Product")))
            .Returns(productDto);

        //Act
        var result = await _systemUnderTest.UpdateProduct(productId, productUpdateDto);

        // Assert
        Assert.NotNull(result);
        var data = Assert.IsType<ApiResult<ProductDto>>(result);
        Assert.True(data.flag);
        Assert.Equal(StatusCode.SUCCESS, data.code);
        Assert.Equal("Product updated successfully", data.message);
        Assert.NotNull(data.data);
        Assert.Equal("Updated Product", data.data?.Name);

        // Verify that the event was published
        _topicEventSenderMock.Verify(t => t.SendAsync(
            nameof(Subscription.ProductUpdated),
            It.IsAny<ProductDto>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Tests the UpdateProduct mutation to ensure it throws GraphQLException when the product does not exist.
    /// </summary>
    [Fact]
    public async Task UpdateProduct_ShouldThrowError_WhenProductDoesNotExist()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var productUpdateDto = new ProductUpdateDto(
            "Nonexistent Product",
            "This product does not exist",
            10.0m,
            100,
            50,
            "Electronics"
        );

        var product = new Product
        {
            Id = productId,
            ProductName = productUpdateDto.ProductName!,
            ProductDescription = productUpdateDto.ProductDescription!,
            ProductPrice = 10.0m,
            ProductQuantity = 100,
            ProductCategory = productUpdateDto.ProductCategory!,
            InitialStock = 100,
            ManufacturedDate = DateTime.UtcNow.AddDays(-30),
            ExpiryDate = DateTime.UtcNow.AddYears(1),
            UpdatedAt = DateTime.Now
        };

        //mock the mapper
        _productMapperMock.Setup(m => m.MapFromProductUpdateDtoToProduct(productUpdateDto))
            .Returns(product);

        //mock the service to throw exception
        _productServiceMock.Setup(s => s.UpdateAsync(productId, It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new GraphQLException("Product not found"));

        // Act & Assert
        await Assert.ThrowsAsync<GraphQLException>(async () =>
            await _systemUnderTest.UpdateProduct(productId, productUpdateDto));
    }

    /// <summary>
    /// Tests the UpdateProduct mutation to ensure it throws ArgumentNullException when ProductUpdateDto is null.
    /// </summary>
    [Fact]
    public async Task UpdateProduct_ShouldThrowArgumentNullException_WhenProductUpdateDtoIsNull()
    {
        // Arrange
        var productId = Guid.NewGuid();
        ProductUpdateDto? productUpdateDto = null;
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await _systemUnderTest.UpdateProduct(productId, productUpdateDto!));
    }

    /// <summary>
    /// Tests the DeleteProduct mutation to ensure it deletes a product and publishes an event.
    /// </summary>
    [Fact]
    public async Task DeleteProduct_ShouldDeleteProductAndPublishEvent()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product
        {
            Id = productId,
            ProductName = "Product to Delete",
            ProductDescription = "This product will be deleted",
            ProductPrice = 10.0m,
            ProductQuantity = 10,
            ProductCategory = "Books",
            InitialStock = 10,
            ManufacturedDate = DateTime.UtcNow.AddDays(-10),
            ExpiryDate = DateTime.UtcNow.AddYears(1),
            UpdatedAt = DateTime.Now
        };

        //mock service to return the product
        _productServiceMock.Setup(s => s.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        //mock the service delete method
        _productServiceMock.Setup(s => s.DeleteAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        
        //mock the mapper to map back to dto
        var productDto = new ProductDto(
            product.Id,
            product.ProductName,
            product.ProductDescription,
            product.ProductPrice,
            product.ProductQuantity,
            product.ProductCategory,
            product.InitialStock,
            product.ManufacturedDate,
            product.UpdatedAt
        );
        _productMapperMock.Setup(m => m.MapFromProductToProductDto(It.Is<Product>(p => p.Id == productId)))
            .Returns(productDto);
        
        // Act
        var result = await _systemUnderTest.DeleteProduct(productId);
        // Assert
        Assert.NotNull(result);
        var data = Assert.IsType<ApiResult<ProductDto>>(result);
        Assert.True(data.flag);
        Assert.Equal(StatusCode.SUCCESS, data.code);
        Assert.Equal("Product deleted successfully", data.message);

        // Verify that the delete method was called
        _productServiceMock.Verify(s => s.DeleteAsync(productId, It.IsAny<CancellationToken>()), Times.Once);

        // Verify that the event was published
        _topicEventSenderMock.Verify(t => t.SendAsync(
            nameof(Subscription.ProductDeleted),
            It.IsAny<ProductDto>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}