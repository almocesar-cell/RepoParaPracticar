namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Domain.Model.Entities;

/// <summary>
/// Contract for aggregate roots carrying automatic creation and update audit timestamps.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public interface IAuditableEntity
{
    /// <summary>Gets or sets the UTC timestamp when the entity was created.</summary>
    DateTimeOffset? CreatedAt { get; set; }

    /// <summary>Gets or sets the UTC timestamp when the entity was last updated.</summary>
    DateTimeOffset? UpdatedAt { get; set; }
}
