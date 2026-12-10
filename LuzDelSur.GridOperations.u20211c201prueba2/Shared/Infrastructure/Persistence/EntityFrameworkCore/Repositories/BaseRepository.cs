using Microsoft.EntityFrameworkCore;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Entity Framework implementation of the common repository operations.</summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
/// <param name="context">Database context.</param>
/// <remarks>Gerardo Palacin</remarks>
public abstract class BaseRepository<TEntity>(AppDbContext context) : IBaseRepository<TEntity> where TEntity : class
{
    /// <summary>Database context.</summary>
    protected readonly AppDbContext Context = context;

    /// <inheritdoc />
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        await Context.Set<TEntity>().AddAsync(entity, cancellationToken);

    /// <inheritdoc />
    public async Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await Context.Set<TEntity>().FindAsync([id], cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<TEntity>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default) =>
        await Context.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);
}
