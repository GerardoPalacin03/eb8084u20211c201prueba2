using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Aggregates.Internal;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.ValueObjects;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Aggregates;

/// <summary>Electric distribution feeder.</summary>
/// <remarks>Gerardo Palacin</remarks>
public partial class DistributionFeeder : AggregateRoot
{
    private DistributionFeeder()
    {
    }

    /// <summary>Creates a feeder.</summary>
    /// <param name="id">Identifier.</param>
    /// <param name="feederCode">Code, up to 18 characters.</param>
    /// <param name="voltageLevel">Voltage level, up to 15 characters.</param>
    /// <param name="certificationWindow">Certification period.</param>
    public DistributionFeeder(int id, string feederCode, string voltageLevel, DateRange certificationWindow)
    {
        Id = id;
        FeederCode = RequireText(feederCode, 18, nameof(feederCode));
        VoltageLevel = RequireText(voltageLevel, 15, nameof(voltageLevel));
        CertificationWindow = certificationWindow;
    }

    /// <summary>Identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Feeder code.</summary>
    public string FeederCode { get; private set; } = string.Empty;

    /// <summary>Voltage level.</summary>
    public string VoltageLevel { get; private set; } = string.Empty;

    /// <summary>Certification period.</summary>
    public DateRange CertificationWindow { get; private set; } = null!;

    /// <summary>Dispatch order being attended, if any.</summary>
    public Guid? ActiveDispatchOrderId { get; private set; }

    /// <summary>Calculated availability. It is not persisted.</summary>
    public EGridReadiness GridReadiness =>
        CertificationWindow.Contains(DateOnly.FromDateTime(DateTime.UtcNow)) 
            ? EGridReadiness.Energized
            : EGridReadiness.InspectionRequired;

    /// <summary>Whether a new crew can be dispatched.</summary>
    /// <returns>False while there is an active dispatch order.</returns>
    public bool IsAvailableForDispatch() => ActiveDispatchOrderId is null;

    /// <summary>Marks the feeder as busy with a dispatch order.</summary>
    /// <param name="dispatchOrderId">Dispatch order identifier.</param>
    /// <returns>False when nothing changed, so repeating the call is safe.</returns>
    public bool StartDispatch(Guid dispatchOrderId)
    {
        if (!IsAvailableForDispatch()) return false;
        ActiveDispatchOrderId = dispatchOrderId;
        return true;
    }

    private static string RequireText(string value, int maxLength, string name)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength)
            throw new ArgumentException($"{name} is required and has up to {maxLength} characters.", name);
        return value;
    }
}
