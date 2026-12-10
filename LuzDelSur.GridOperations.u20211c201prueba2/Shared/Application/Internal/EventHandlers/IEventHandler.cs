using Cortex.Mediator.Notifications;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Events;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Application.Internal.EventHandlers;

/// <summary>Handler of a domain event.</summary>
/// <typeparam name="TEvent">Event type.</typeparam>
/// <remarks>Gerardo Palacin</remarks>
public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}
