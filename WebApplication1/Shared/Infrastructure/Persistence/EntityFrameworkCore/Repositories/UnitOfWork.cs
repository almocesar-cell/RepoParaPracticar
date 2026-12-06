using Portchain.BerthManagement.Platform.u20241f027.Shared.Domain.Repositories;
using Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IUnitOfWork"/> supporting atomic transactions.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    /// <inheritdoc />
    public async Task CompleteAsync(CancellationToken cancellationToken = default) =>
        await context.SaveChangesAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await operation(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
