namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.ValueObjects;

/// <summary>Status of a dispatch order.</summary>
/// <remarks>Gerardo Palacin</remarks>
public enum EOrderStatus
{
    /// <summary>Waiting for attention.</summary>
    Pending,

    /// <summary>A crew is working on it.</summary>
    InProgress,

    /// <summary>Finished.</summary>
    Completed,

    /// <summary>Cancelled.</summary>
    Cancelled
}
