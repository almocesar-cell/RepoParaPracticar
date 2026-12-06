using Microsoft.EntityFrameworkCore;
using Portchain.BerthManagement.Platform.u20241f027.Shared.Domain.Repositories;
using Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// Generic EF Core implementation of <see cref="IBaseRepository{TEntity}"/>.
/// </summary>
/// <typeparam name="TEntity">Aggregate root entity type.</typeparam>
/// <remarks>César Alejandro Alca Morán</remarks>
public class BaseRepository<TEntity>(AppDbContext context) : IBaseRepository<TEntity> where TEntity : class
{
    /// <summary>Database context shared with derived repositories.</summary>
    protected readonly AppDbContext Context = context;

    /// <inheritdoc />
    public async Task AddAsync(TEntity entity) => await Context.Set<TEntity>().AddAsync(entity);

    /// <inheritdoc />
    public async Task<TEntity?> FindByIdAsync(int id) => await Context.Set<TEntity>().FindAsync(id);

    /// <inheritdoc />
    public async Task<IEnumerable<TEntity>> ListAsync() => await Context.Set<TEntity>().ToListAsync();

    /// <inheritdoc />
    public void Update(TEntity entity) => Context.Set<TEntity>().Update(entity);

    /// <inheritdoc />
    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);
}
