using Cortex.Mediator.Notifications;
using Portchain.BerthManagement.Platform.u20241f027.Shared.Domain.Model.Events;

namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Application.Internal.EventHandlers;

/// <summary>
/// Handler contract for processing domain events via Cortex.Mediator.
/// </summary>
/// <typeparam name="TEvent">Domain event type.</typeparam>
/// <remarks>César Alejandro Alca Morán</remarks>
public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent;
