namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Domain.Repositories;

/// <summary>
/// Unit of work contract supporting persistence commits and atomic database transactions.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public interface IUnitOfWork
{
    /// <summary>Saves pending changes to the database.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task CompleteAsync(CancellationToken cancellationToken = default);

    /// <summary>Executes an asynchronous operation inside a single atomic database transaction.</summary>
    /// <typeparam name="TResult">Result type returned by the operation.</typeparam>
    /// <param name="operation">Operation to run atomically.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result produced by <paramref name="operation"/>.</returns>
    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}
