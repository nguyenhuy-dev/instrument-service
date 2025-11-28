using MediatR;
namespace InstrumentService.Application.Interfaces.Message
{
    /// <summary>
    ///     Interface for notification handler.
    /// </summary>
    /// <typeparam name="TNotification">The type of the notification.</typeparam>
    /// <seealso cref="MediatR.INotificationHandler&lt;TNotification&gt;" />
    public interface INotificationHandlerMediator<in TNotification> : INotificationHandler<TNotification> where TNotification : INotificationMediator
    {
    }
}
