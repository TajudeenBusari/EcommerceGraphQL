// <copyright file = "GenericMongoRepositoryTest.cs" company = "TJTECHY">
//     Copyright (c) TJTECHY.All rights reserved.
// EcommerceMicroservicesDotNet
// </copyright>

using common_utils.Shared.Repository;
using MongoDB.Driver;
using Moq;

namespace TestCommonUtils.Common_Utils;

public class GenericMongoRepositoryTest
{
    private readonly Mock<IMongoCollection<TestEntity>> _collection;
    private readonly GenericMongoRepository<TestEntity> _repository;


    public GenericMongoRepositoryTest()
    {
        _collection = new Mock<IMongoCollection<TestEntity>>();
        var databaseMock = new Mock<IMongoDatabase>();
        databaseMock.Setup(db => db.GetCollection<TestEntity>("TestEntities", null))
            .Returns(_collection.Object);
        //create repository instance
        _repository = new GenericMongoRepository<TestEntity>(databaseMock.Object, "TestEntities");
    }

    /// <summary>
    /// Tests GetAllAsyncByFindSync method to ensure it returns all entities from the collection.
    /// </summary>
    [Fact]
    public async Task TestGetAllAsyncByFindSync_ReturnsAllEntities()
    {
        //Arrange
        var entities = new List<TestEntity>
        {
            new() { Id = Guid.NewGuid() },
            new() { Id = Guid.NewGuid() }
        };

        var mockCursor = new Mock<IAsyncCursor<TestEntity>>();
        mockCursor.SetupSequence(c => c.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        mockCursor.SetupGet(c => c.Current).Returns(entities);
        mockCursor.Setup(c => c.Dispose());

        _collection.Setup(c => c.FindSync(
            It.IsAny<FilterDefinition<TestEntity>>(),
            It.IsAny<FindOptions<TestEntity, TestEntity>>(),
            It.IsAny<CancellationToken>()
        )).Returns(mockCursor.Object);

        //Act
        var result = await _repository.GetAllAsyncByFindSync();
        //Assert
        Assert.Equal(entities, result);
    }

    /// <summary>
    /// Tests CreateAsync method to ensure it inserts an entity into the collection.
    /// </summary>
    [Fact]
    public async Task TestCreateAsync_InsertsEntity()
    {
        //Arrange
        var testEntity = new TestEntity { Id = Guid.NewGuid() };
        var result = await _repository.CreateAsync(testEntity);
        //Assert
        Assert.Equal(testEntity.Id, result.Id);
        _collection.Verify(c => c.InsertOneAsync(
            testEntity,
            It.IsAny<InsertOneOptions>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Tests CreateAsync method to ensure it passes the CancellationToken correctly.
    /// </summary>
    [Fact]
    public async Task TestCreateAsync_PassesCancellationToken()
    {
        // Arrange
        var testEntity = new TestEntity { Id = Guid.NewGuid() };
        var cts = new CancellationTokenSource();
        var cancellationToken = cts.Token;

        // Act
        await _repository.CreateAsync(testEntity, cancellationToken);

        // Assert
        _collection.Verify(c => c.InsertOneAsync(
            testEntity,
            It.IsAny<InsertOneOptions>(),
            cancellationToken), Times.Once);
    }

    /// <summary>
    /// Tests CreateAsync method to ensure it uses default InsertOneOptions when none are provided.
    /// </summary>
    [Fact]
    public async Task TestCreateAsync_WithNullOptions_UsesDefaultOptions()
    {
        // Arrange
        var testEntity = new TestEntity { Id = Guid.NewGuid() };

        // Act
        await _repository.CreateAsync(testEntity, CancellationToken.None);

        // Assert
        _collection.Verify(c => c.InsertOneAsync(
            testEntity,
            null,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Tests UpdateAsync method to ensure it updates an entity in the collection.
    /// </summary>
    [Fact]
    public async Task TestUpdateAsync_UpdatesEntity()
    {
        //Arrange
        var testId = Guid.NewGuid();
        var testEntity = new TestEntity { Id = testId };
        var updatedEntity = new TestEntity { Id = testEntity.Id };

        _collection.Setup(c => c.FindOneAndReplaceAsync(
            It.IsAny<FilterDefinition<TestEntity>>(),
            updatedEntity,
            It.IsAny<FindOneAndReplaceOptions<TestEntity>>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(updatedEntity);
        //Act
        var result = await _repository.UpdateAsync(testId, updatedEntity);
        //Assert
        Assert.Equal(updatedEntity.Id, result.Id);
        _collection.Verify(c => c.FindOneAndReplaceAsync(
            It.Is<FilterDefinition<TestEntity>>(f => true),
            updatedEntity,
            It.IsAny<FindOneAndReplaceOptions<TestEntity>>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Tests DeleteAsync method to ensure it deletes an entity from the collection.
    /// </summary>
    [Fact]
    public async Task TestDeleteAsync_DeletesEntity()
    {
        //Arrange
        var testId = Guid.NewGuid();
        var expectedEntity = new TestEntity { Id = testId };
        _collection.Setup(c => c.FindOneAndDeleteAsync(
            It.IsAny<FilterDefinition<TestEntity>>(),
            It.IsAny<FindOneAndDeleteOptions<TestEntity>>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(expectedEntity);
        //Act
        var result = await _repository.DeleteAsync(testId);
        //Assert
        Assert.NotNull(result);
        Assert.Equal(expectedEntity.Id, result.Id);
        
        _collection.Verify(c => c.FindOneAndDeleteAsync(
            It.Is<FilterDefinition<TestEntity>>(f => true),
            It.IsAny<FindOneAndDeleteOptions<TestEntity>>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}