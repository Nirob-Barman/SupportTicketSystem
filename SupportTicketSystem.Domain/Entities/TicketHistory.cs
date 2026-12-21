using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketHistory : BaseEntity
    {
        public Guid TicketId { get; private set; }

        public Ticket Ticket { get; private set; } = null!;

        public Guid ChangedById { get; private set; }

        public User ChangedBy { get; private set; } = null!;

        public TicketHistoryType ChangeType { get; private set; }

        public string? OldValue { get; private set; }

        public string? NewValue { get; private set; }

        public string? Description { get; private set; }

        private TicketHistory()
        {
        }

        public TicketHistory(
            Guid ticketId,
            Guid changedById,
            TicketHistoryType changeType,
            string? oldValue,
            string? newValue,
            string? description = null)
        {
            TicketId = ticketId;
            ChangedById = changedById;
            ChangeType = changeType;
            OldValue = oldValue;
            NewValue = newValue;
            Description = description;
        }
    }
}
