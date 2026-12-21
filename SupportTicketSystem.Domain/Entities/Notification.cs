using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public Guid UserId { get; private set; }

        public User User { get; private set; } = null!;

        public Guid? TicketId { get; private set; }

        public Ticket? Ticket { get; private set; }

        public NotificationType Type { get; private set; }

        public string Message { get; private set; } = string.Empty;

        public bool IsRead { get; private set; }

        public DateTime? ReadAt { get; private set; }

        private Notification()
        {
        }

        public Notification(
            Guid userId,
            NotificationType type,
            string message,
            Guid? ticketId = null)
        {
            UserId = userId;
            Type = type;
            Message = message;
            TicketId = ticketId;
            IsRead = false;
        }

        public void MarkAsRead()
        {
            if (IsRead)
                return;

            IsRead = true;
            ReadAt = DateTime.UtcNow;

            MarkAsUpdated();
        }
    }
}
