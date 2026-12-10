namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Repositories;

/// <summary>Confirms the changes made through the repositories.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IUnitOfWork
{
    /// <summary>Saves the pending changes.</summary>
    Task CompleteAsync(CancellationToken cancellationToken = default);

    /// <summary>Runs an operation atomically, joining the current transaction if there is one.</summary>
    /// <param name="operation">Work to run.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default);
}
