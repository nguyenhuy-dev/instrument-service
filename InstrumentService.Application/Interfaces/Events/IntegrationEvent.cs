using InstrumentService.Application.Interfaces.Message;
namespace InstrumentService.Application.Interfaces.Events
{
    /// <summary>
    ///     Integration Event for Event Bus.
    /// </summary>
    /// <seealso cref="InstrumentService.Application.Interfaces.Message.INotificationMediator" />
    public class IntegrationEvent : INotificationMediator
    {

        /// <summary>
        ///     Initializes a new instance of the <see cref="IntegrationEvent" /> class.
        /// </summary>
        public IntegrationEvent()
        {
            EventId = Guid.NewGuid();
            EventCreationDate = DateTime.UtcNow;
        }
        /// <summary>
        ///     Gets the event identifier.
        /// </summary>
        /// <value>
        ///     The event identifier.
        /// </value>
        public Guid EventId { get; private set; }

        /// <summary>
        ///     Gets the event creation date.
        /// </summary>
        /// <value>
        ///     The event creation date.
        /// </value>
        public DateTime EventCreationDate { get; private set; }
    }
}
