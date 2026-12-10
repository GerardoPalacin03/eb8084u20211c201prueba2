using Microsoft.EntityFrameworkCore;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Aggregates;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>Fluent API mapping of the Substations context.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the mapping.</summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplySubstationsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<DistributionFeeder>().HasKey(f => f.Id);
        builder.Entity<DistributionFeeder>().Property(f => f.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<DistributionFeeder>().Property(f => f.FeederCode).IsRequired().HasMaxLength(18);
        builder.Entity<DistributionFeeder>().Property(f => f.VoltageLevel).IsRequired().HasMaxLength(15);
        // The MySQL provider cannot read DateOnly directly, so dates travel as DateTime
        builder.Entity<DistributionFeeder>().OwnsOne(f => f.CertificationWindow, window =>
        {
            window.WithOwner().HasForeignKey("Id");
            window.Property(r => r.StartDate).HasColumnName("certification_start_date").HasColumnType("date")
                .HasConversion(date => date.ToDateTime(TimeOnly.MinValue), value => DateOnly.FromDateTime(value));
            window.Property(r => r.EndDate).HasColumnName("certification_end_date").HasColumnType("date")
                .HasConversion(date => date.ToDateTime(TimeOnly.MinValue), value => DateOnly.FromDateTime(value));
        });
        builder.Entity<DistributionFeeder>().Navigation(f => f.CertificationWindow).IsRequired();
        builder.Entity<DistributionFeeder>().Ignore(f => f.GridReadiness);
        builder.Entity<DistributionFeeder>().Ignore(f => f.DomainEvents);
    }
}
