// <copyright file = "GenericServiceTest.cs" company = "TJTECHY">
//     Copyright (c) TJTECHY.All rights reserved.
// EcommerceMicroservicesDotNet
// </copyright>

using common_utils.Shared.Repository;
using common_utils.Shared.Service;
using HotChocolate;
using Moq;

namespace TestCommonUtils.Common_Utils;

/**
 * Unit tests for GenericService<T>.
 * TestProductService framework like xUnit do not support generic test classes directly.
 * To test GenericService<T>, we can create a non-generic derived test class for a specific entity type.
 * Below is a generic test class template that can be used as a base for specific entity tests.
 * Moq cannot mock T because T must be a concrete type at runtime and must be instantiable.
 * Therefore, we will create derived test classes for specific entity types to perform actual tests.
 */
public class GenericServiceTest
{
    private readonly Mock<IGenericRepository<TestEntity>> _repositoryMock;
    private readonly GenericService<TestEntity> _service;

    public GenericServiceTest()
    {
        _repositoryMock = new Mock<IGenericRepository<TestEntity>>();
        _service = new GenericService<TestEntity>(_repositoryMock.Object);
    }

    /// <summary>
    /// TestProductService for GetByIdAsync when the entity exists.
    /// </summary>
    [Fact]
    public async Task TestGetByIdAsync_EntityExists_ReturnsEntity()
    {
        // Arrange
        var testId = Guid.NewGuid();

        //What will be returned when T is requested
        var testEntity = new TestEntity { Id = testId };

        _repositoryMock.Setup(r => r.GetByIdAsync(testId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(testEntity);

        // Act
        var result = await _service.GetByIdAsync(testId);

        // Assert
        Assert.Equal(testEntity, result);
    }

    /// <summary>
    /// TestProductService for GetByIdAsync when the entity does not exist.
    /// </summary>
    [Fact]
    public async Task TestGetByIdAsync_EntityDoesNotExist_ThrowsGraphQLException()
    {
        // Arrange
        var testId = Guid.NewGuid();
#pragma warning disable CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
        _repositoryMock.Setup(r => r.GetByIdAsync(testId, It.IsAny<CancellationToken>()))
#pragma warning restore CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            .ReturnsAsync((TestEntity)null);
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

        // Act & Assert
        var exception = await Assert.ThrowsAsync<GraphQLException>(() => _service.GetByIdAsync(testId));
        Assert.Contains("was not found", exception.Message);
    }

    /// <summary>
    /// TestProductService for GetAllAsync.
    /// </summary>
    [Fact]
    public async Task TestGetAllAsync_ReturnsAllEntities()
    {
        // Arrange
        var testEntities = new List<TestEntity>
        {
            new() { Id = Guid.NewGuid() },
            new() { Id = Guid.NewGuid() }
        };

        _repositoryMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(testEntities);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(testEntities, result);
    }

    /// <summary>
    /// Tests for CreateAsync.
    /// </summary>
    [Fact]
    public async Task TestCreateAsync_CreatesEntity()
    {
        var testEntity = new TestEntity { Id = Guid.NewGuid() };
        _repositoryMock.Setup(r => r.CreateAsync(testEntity, It.IsAny<CancellationToken>()))
            .ReturnsAsync(testEntity);
        var result = await _service.CreateAsync(testEntity);
        Assert.Equal(testEntity, result);
    }

    /// <summary>
    /// Tests for UpdateAsync when the entity exists.
    /// </summary>
    [Fact]
    public async Task TestUpdateAsync_EntityExists_UpdatesEntity()
    {
        var testId = Guid.NewGuid();
        var existingEntity = new TestEntity { Id = testId };
        var updatedEntity = new TestEntity { Id = existingEntity.Id };
        _repositoryMock.Setup(r => r.GetByIdAsync(testId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEntity);
        _repositoryMock.Setup(r => r.UpdateAsync(testId, updatedEntity, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedEntity);
        var result = await _service.UpdateAsync(testId, updatedEntity);
        Assert.Equal(updatedEntity, result);
    }

    /// <summary>
    /// Tests for UpdateAsync when the entity does not exist.
    /// </summary>
    [Fact]
    public async Task TestUpdateAsync_EntityDoesNotExist_ThrowsGraphQLException()
    {
        var testId = Guid.NewGuid();
        var updatedEntity = new TestEntity { Id = testId };
#pragma warning disable CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
        _repositoryMock.Setup(r => r.GetByIdAsync(testId, It.IsAny<CancellationToken>()))
            
#pragma warning restore CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            
            .ReturnsAsync((TestEntity)null);
        
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
        
        var exception = await Assert.ThrowsAsync<GraphQLException>(() => _service.UpdateAsync(testId, updatedEntity));
        Assert.Contains("was not found", exception.Message);
    }

    /// <summary>
    /// Tests for DeleteAsync when the entity exists.
    /// </summary>
    [Fact]
    public async Task TestDeleteAsync_EntityExists_DeletesEntity()
    {
        var testId = Guid.NewGuid();
        var existingEntity = new TestEntity { Id = testId };
        _repositoryMock.Setup(r => r.GetByIdAsync(testId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEntity);
        _repositoryMock.Setup(r => r.DeleteAsync(testId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEntity)
            .Verifiable();

        await _service.DeleteAsync(testId);
        _repositoryMock.Verify();
    }
}