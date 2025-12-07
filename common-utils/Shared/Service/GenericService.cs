// <copyright file="GenericService"
//Author="tjtechy">
//EcommerceMicroservicesDotNet
//Copyright (C) TJTECHY
//</copyright>


using Common_Utils.CommonTypes;
using Common_Utils.Shared.Domain;
using Common_Utils.Shared.Repository;

namespace Common_Utils.Shared.Service;

public class GenericService<T>: IGenericService<T> where T : IEntity
{
    private readonly IGenericRepository<T> _repository;
    
    public GenericService(IGenericRepository<T> repository)
    {
        _repository = repository;
    }
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="EntityNotFoundException{T,Guid}"></exception>
    public virtual async Task<T> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        //first check if entity exists
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage($"{typeof(T).Name} with ID {id} was not found)")
                    .SetCode(StatusCode.NOT_FOUND.ToString())
                    .Build()
            );
        }

        return entity;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }

    public virtual async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        return await _repository.CreateAsync(entity, cancellationToken);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="entityUpdate"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    
    public virtual async Task<T> UpdateAsync(Guid id, T entityUpdate, CancellationToken cancellationToken = default)
    {
        //first check if entity exists
        var existingEntity = await _repository.GetByIdAsync(id, cancellationToken);
        if (existingEntity == null)
        {
            throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage($"{typeof(T).Name} with ID {id} was not found")
                    .SetCode(StatusCode.NOT_FOUND.ToString())
                    .Build());
        }
        //Enure the ID remains unchanged
        entityUpdate.Id = existingEntity.Id;
        
        //replace document (safe now because Id has not changed)
        //entityUpdate.Id = existingEntity.Id prevents the immutable _id MongoDB error.
        return await _repository.UpdateAsync(id, entityUpdate, cancellationToken);
        
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <exception cref="EntityNotFoundException{T,Guid}"></exception>
    public virtual async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        //first check if entity exists
        var existingEntity = await _repository.GetByIdAsync(id, cancellationToken);
        if (existingEntity == null)
        {
            throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage($"{typeof(T).Name} with ID {id} was not found")
                    .SetCode(StatusCode.NOT_FOUND.ToString())
                    .Build());
        }
        await _repository.DeleteAsync(id, cancellationToken);
    }
}