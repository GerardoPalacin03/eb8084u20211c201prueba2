using Microsoft.EntityFrameworkCore;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Infrastructure.Persistence.EntityFrameworkCore.Seeding;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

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
        builder.UseSeeding((context, _) => DistributionFeederSeeder.Seed(context));
        builder.UseAsyncSeeding((context, _, cancellationToken) =>
            DistributionFeederSeeder.SeedAsync(context, cancellationToken));
        base.OnConfiguring(builder);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplySubstationsConfiguration();
        builder.ApplyOutagesConfiguration();
        // Must be the last call
        builder.UseSnakeCaseNamingConvention();
    }
}