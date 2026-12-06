namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Domain.Repositories;

/// <summary>
/// Base repository contract defining common persistence operations.
/// </summary>
/// <typeparam name="TEntity">Aggregate root entity type.</typeparam>
/// <remarks>César Alejandro Alca Morán</remarks>
public interface IBaseRepository<TEntity>
{
    /// <summary>Adds a new entity to the persistence context.</summary>
    /// <param name="entity">Entity instance to add.</param>
    Task AddAsync(TEntity entity);

    /// <summary>Finds an entity by its integer primary key.</summary>
    /// <param name="id">Entity identifier.</param>
    /// <returns>The entity if found; otherwise null.</returns>
    Task<TEntity?> FindByIdAsync(int id);

    /// <summary>Lists all entities of the given type.</summary>
    /// <returns>Collection of stored entities.</returns>
    Task<IEnumerable<TEntity>> ListAsync();

    /// <summary>Marks an entity as modified.</summary>
    /// <param name="entity">Entity instance to update.</param>
    void Update(TEntity entity);

    /// <summary>Marks an entity for deletion.</summary>
    /// <param name="entity">Entity instance to remove.</param>
    void Remove(TEntity entity);
}
