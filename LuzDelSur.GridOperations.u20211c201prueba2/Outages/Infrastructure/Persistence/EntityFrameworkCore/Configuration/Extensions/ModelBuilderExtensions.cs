using Microsoft.EntityFrameworkCore;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.ValueObjects;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>Fluent API mapping of the Outages context.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the mapping.</summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyOutagesConfiguration(this ModelBuilder builder)
    {
        builder.Entity<OutageDispatchOrder>().HasKey(o => o.Id);
        builder.Entity<OutageDispatchOrder>().Property(o => o.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<OutageDispatchOrder>().Property(o => o.DispatchOrderId).IsRequired();
        builder.Entity<OutageDispatchOrder>().HasIndex(o => o.DispatchOrderId).IsUnique();
        builder.Entity<OutageDispatchOrder>().Property(o => o.FeederId).IsRequired();
        builder.Entity<OutageDispatchOrder>().Property(o => o.AffectedCustomersCount).IsRequired();
        builder.Entity<OutageDispatchOrder>().Property(o => o.IncidentCategory)
            .HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Entity<OutageDispatchOrder>().Property(o => o.CrewLeaderCode)
            .HasConversion(code => code.Value, value => new CrewLeaderCode(value))
            .IsRequired().HasMaxLength(14);
        builder.Entity<OutageDispatchOrder>().Property(o => o.OrderStatus)
            .HasConversion<string>().IsRequired().HasMaxLength(22);
        builder.Entity<OutageDispatchOrder>().Property(o => o.ReportedAt).IsRequired();
        builder.Entity<OutageDispatchOrder>().Ignore(o => o.EstimatedCompensationPenalty);
        builder.Entity<OutageDispatchOrder>().Ignore(o => o.DomainEvents);
    }
}
