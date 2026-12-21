using SupportTicketSystem.Domain.Common;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketReply : BaseEntity
    {
        public Guid TicketId { get; private set; }

        public Ticket Ticket { get; private set; } = null!;

        public Guid SenderId { get; private set; }

        public User Sender { get; private set; } = null!;

        public string Message { get; private set; } = string.Empty;

        private TicketReply()
        {
        }

        public TicketReply(
            Guid ticketId,
            Guid senderId,
            string message)
        {
            TicketId = ticketId;
            SenderId = senderId;
            Message = message;
        }

        public void UpdateMessage(string message)
        {
            Message = message;
            MarkAsUpdated();
        }
    }

}
