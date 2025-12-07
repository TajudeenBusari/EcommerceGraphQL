// <copyright file="MongoRepository"
//Author="tjtechy">
//EcommerceMicroservicesDotNet
//Copyright (C) TJTECHY
//</copyright>


using Common_Utils.Shared.Domain;
using MongoDB.Driver;

namespace Common_Utils.Shared.Repository;

public class GenericMongoRepository<T>: IGenericRepository<T> where T : IEntity
{
    private readonly IMongoCollection<T> _collection;

    protected GenericMongoRepository(IMongoDatabase database, string collectionName)
    {
        _collection = database.GetCollection<T>(collectionName);
    }
    
    
    public virtual Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _collection.Find(_ => true).ToListAsync(cancellationToken);
    }

    public virtual Task<T> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
       return _collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        
    }

    public virtual async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(entity, options: null, cancellationToken);
        //return Task.FromResult(entity);
        return entity;
    }

    public Task<T> UpdateAsync(Guid id, T entity, CancellationToken cancellationToken = default)
    {
        var filter = Builders<T>.Filter.Eq(x => x.Id, id);
        return _collection.FindOneAndReplaceAsync(filter, entity, new FindOneAndReplaceOptions<T>
        {
            ReturnDocument = ReturnDocument.After
        }, cancellationToken);
       
    }

    public virtual Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<T>.Filter.Eq(x => x.Id, id);
        return _collection.DeleteOneAsync(filter, cancellationToken);
    }
}