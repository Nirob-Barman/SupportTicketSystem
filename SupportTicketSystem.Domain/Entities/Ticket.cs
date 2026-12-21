using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public string Title { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public Guid CustomerId { get; private set; }

        public User Customer { get; private set; } = null!;

        public Guid? AssignedAgentId { get; private set; }

        public User? AssignedAgent { get; private set; }

        public Guid CategoryId { get; private set; }

        public Category Category { get; private set; } = null!;

        public TicketStatus Status { get; private set; }

        public TicketPriority Priority { get; private set; }

        private Ticket()
        {
        }

        public Ticket(
            string title,
            string description,
            Guid customerId,
            Guid categoryId)
        {
            Title = title;
            Description = description;
            CustomerId = customerId;
            CategoryId = categoryId;

            Status = TicketStatus.Open;
            Priority = TicketPriority.Medium;
        }

        public void UpdateDetails(string title, string description)
        {
            Title = title;
            Description = description;
            MarkAsUpdated();
        }

        public void AssignAgent(Guid agentId)
        {
            AssignedAgentId = agentId;
            MarkAsUpdated();
        }

        public void UpdateStatus(TicketStatus status)
        {
            Status = status;
            MarkAsUpdated();
        }

        public void UpdatePriority(TicketPriority priority)
        {
            Priority = priority;
            MarkAsUpdated();
        }

        public void Cancel()
        {
            if (Status == TicketStatus.Resolved ||
                Status == TicketStatus.Closed)
            {
                throw new InvalidOperationException(
                    "Resolved or closed tickets cannot be cancelled.");
            }

            Status = TicketStatus.Closed;
            MarkAsUpdated();
        }
    }
}
