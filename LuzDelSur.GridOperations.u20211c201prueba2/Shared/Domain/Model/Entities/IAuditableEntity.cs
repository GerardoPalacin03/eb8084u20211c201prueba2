namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Entities;

/// <summary>Entity with audit timestamps filled by the system.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IAuditableEntity
{
    /// <summary>Creation date and time.</summary>
    DateTimeOffset? CreatedAt { get; set; }

    /// <summary>Last update date and time.</summary>
    DateTimeOffset? UpdatedAt { get; set; }
}
