using System.Globalization;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Commands;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Errors;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Events;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.ValueObjects;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Aggregates.Internal;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Exceptions;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Aggregates;

/// <summary>Order to attend a service interruption.</summary>
/// <remarks>Gerardo Palacin</remarks>
public partial class OutageDispatchOrder : AggregateRoot
{
    /// <summary>Date format of requests and responses.</summary>
    public const string ReportedAtFormat = "yyyy-MM-dd HH:mm:ss";

    private const decimal PenaltyPerCustomer = 3.75m;

    private OutageDispatchOrder()
    {
    }

    /// <summary>Creates a dispatch order and records that the dispatch started.</summary>
    /// <param name="command">Order data.</param>
    public OutageDispatchOrder(CreateOutageDispatchOrderCommand command)
    {
        if (command.AffectedCustomersCount <= 0) 
            throw new DomainValidationException(OutagesError.InvalidAffectedCustomersCount);
        
        FeederId = command.FeederId; 
        AffectedCustomersCount = command.AffectedCustomersCount;
        IncidentCategory = ParseName<EIncidentCategory>(command.IncidentCategory, OutagesError.InvalidIncidentCategory);
        CrewLeaderCode = new CrewLeaderCode(command.CrewLeaderCode);
        OrderStatus = ParseName<EOrderStatus>(command.OrderStatus, OutagesError.InvalidOrderStatus);
        ReportedAt = ParseReportedAt(command.ReportedAt);
        DispatchOrderId = Guid.NewGuid();

        AddDomainEvent(new OutageDispatchStartedEvent(FeederId, DispatchOrderId, ReportedAt));
    }

    /// <summary>Identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Unique dispatch identifier shared with other contexts.</summary>
    public Guid DispatchOrderId { get; private set; }

    /// <summary>Feeder with the incident.</summary>
    public int FeederId { get; private set; }

    /// <summary>Customers without service.</summary>
    public int AffectedCustomersCount { get; private set; }

    /// <summary>Kind of incident.</summary>
    public EIncidentCategory IncidentCategory { get; private set; }

    /// <summary>Crew leader.</summary>
    public CrewLeaderCode CrewLeaderCode { get; private set; } = null!;

    /// <summary>Order status.</summary>
    public EOrderStatus OrderStatus { get; private set; }

    /// <summary>Moment of the report, in UTC.</summary>
    public DateTime ReportedAt { get; private set; }

    /// <summary>Calculated penalty. It is not persisted.</summary>
    public decimal EstimatedCompensationPenalty => IncidentCategory == EIncidentCategory.UnplannedFault 
        ? Math.Round(AffectedCustomersCount * PenaltyPerCustomer, 2) : 0.00m;

    // Only exact names are valid: numbers such as "1" are rejected
    private static TEnum ParseName<TEnum>(string value, OutagesError error) where TEnum : struct, Enum => 
        Enum.GetNames<TEnum>().Contains(value) ? Enum.Parse<TEnum>(value) 
            : throw new DomainValidationException(error);

    private static DateTime ParseReportedAt(string value)
    {
        if (!DateTime.TryParseExact(value, ReportedAtFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var reportedAt))
            throw new DomainValidationException(OutagesError.InvalidReportedAt);
        if (reportedAt > DateTime.UtcNow)
            throw new DomainValidationException(OutagesError.FutureReportedAt);
        return reportedAt;
    }
}
