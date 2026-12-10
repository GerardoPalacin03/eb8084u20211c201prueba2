namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Repositories;

/// <summary>Common operations of the repositories.</summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
/// <remarks>Gerardo Palacin</remarks>
public interface IBaseRepository<TEntity>
{
    /// <summary>Adds an entity.</summary>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Finds an entity by its id.</summary>
    Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Lists the entities without tracking them.</summary>
    Task<IEnumerable<TEntity>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default);
}
