using Microsoft.EntityFrameworkCore;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.ValueObjects;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Infrastructure.Persistence.EntityFrameworkCore.Seeding;

/// <summary>Registers the initial feeders that are missing.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class DistributionFeederSeeder
{
    private static DistributionFeeder[] InitialFeeders() =>
    [
        new(1, "LDS-SURCO-01", "22.9kV-MT", new DateRange(new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31))),
        new(2, "LDS-MIRA-02", "10kV-MT", new DateRange(new DateOnly(2026, 1, 1), new DateOnly(2028, 6, 15))),
        new(3, "LDS-SJM-03", "60kV-AT", new DateRange(new DateOnly(2026, 2, 1), new DateOnly(2027, 2, 1))),
        new(4, "LDS-ATE-04", "22.9kV-MT", new DateRange(new DateOnly(2026, 3, 15), new DateOnly(2029, 3, 15))),
        new(5, "LDS-CHOR-05", "10kV-MT", new DateRange(new DateOnly(2026, 5, 10), new DateOnly(2030, 5, 10)))
    ];

    /// <summary>Synchronous seeding, used by EnsureCreated.</summary>
    public static void Seed(DbContext context)
    {
        var existingIds = context.Set<DistributionFeeder>().Select(feeder => feeder.Id).ToList();
        context.Set<DistributionFeeder>().AddRange(InitialFeeders().Where(f => !existingIds.Contains(f.Id)));
        context.SaveChanges();
    }

    /// <summary>Asynchronous seeding, used by EnsureCreatedAsync.</summary>
    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        var existingIds = await context.Set<DistributionFeeder>().Select(feeder => feeder.Id)
            .ToListAsync(cancellationToken);
        context.Set<DistributionFeeder>().AddRange(InitialFeeders().Where(f => !existingIds.Contains(f.Id)));
        await context.SaveChangesAsync(cancellationToken);
    }
}
