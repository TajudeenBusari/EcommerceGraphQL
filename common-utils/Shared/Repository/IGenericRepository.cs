// <copyright file="IGenericRepository"
//Author="tjtechy">
//EcommerceMicroservicesDotNet
//Copyright (C) TJTECHY
//</copyright>


using Common_Utils.Shared.Domain;

namespace Common_Utils.Shared.Repository;

/**
 * Creates a generic interface that can work with any type T, T is a type parameter
 * that will be specified when implementing the interface.
 * Generic type constraint "where T : IEntity" ensures that T must implement the IEntity interface.
 */
public interface IGenericRepository<T> where T : IEntity
{
    Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default);
    Task<T> UpdateAsync(Guid id, T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    //Task<bool> ExistsAsync(Guid id);
    
}