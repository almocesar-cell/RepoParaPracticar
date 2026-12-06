using Portchain.BerthManagement.Platform.u20241f027.PortCalls.Domain.Model.Aggregates;
using Portchain.BerthManagement.Platform.u20241f027.PortCalls.Domain.Model.Commands;

namespace Portchain.BerthManagement.Platform.u20241f027.PortCalls.Application.CommandServices;

/// <summary>
/// Command service contract for scheduling <see cref="VesselCall"/> aggregates.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public interface IVesselCallCommandService
{
    /// <summary>Schedules and persists a new vessel call inside an atomic transaction.</summary>
    /// <param name="command">Create vessel call command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The persisted <see cref="VesselCall"/> aggregate.</returns>
    Task<VesselCall> Handle(CreateVesselCallCommand command, CancellationToken cancellationToken = default);
}
