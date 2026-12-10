using Microsoft.EntityFrameworkCore;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>Database context of the grid operations platform.</summary>
/// <param name="options">Context options.</param>
/// <remarks>Gerardo Palacin</remarks>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Fills CreatedAt and UpdatedAt
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Must be the last call
        builder.UseSnakeCaseNamingConvention();
    }
}