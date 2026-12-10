namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.ValueObjects;

/// <summary>Period between two dates, both included.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record DateRange
{
    /// <summary>Creates a valid period.</summary>
    /// <param name="startDate">First day.</param>
    /// <param name="endDate">Last day.</param>
    public DateRange(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate) throw new ArgumentException("EndDate cannot be before StartDate.");
        StartDate = startDate;
        EndDate = endDate;
    }

    /// <summary>First day of the period.</summary>
    public DateOnly StartDate { get; private set; }

    /// <summary>Last day of the period.</summary>
    public DateOnly EndDate { get; private set; }

    /// <summary>Whether a date is inside the period.</summary>
    public bool Contains(DateOnly date) => StartDate <= date && date <= EndDate;
}
