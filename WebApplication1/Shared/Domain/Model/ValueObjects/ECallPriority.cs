namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Domain.Model.ValueObjects;

/// <summary>
/// Priority classification for scheduling a vessel call.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public enum ECallPriority
{
    /// <summary>Standard priority requiring at least 1.00 m draft clearance.</summary>
    Standard,

    /// <summary>Priority call requiring at least 0.75 m draft clearance.</summary>
    Priority,

    /// <summary>Emergency call requiring at least 0.50 m draft clearance.</summary>
    Emergency
}
