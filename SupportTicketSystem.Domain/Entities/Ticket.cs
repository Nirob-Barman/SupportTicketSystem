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

        // Ticket Replies (One-to-Many)
        public ICollection<TicketReply> Replies { get; private set; }
            = new List<TicketReply>();

        // Ticket Attachments (One-to-Many)
        public ICollection<Attachment> Attachments { get; private set; }
            = new List<Attachment>();

        // Assignment History (One-to-Many)
        public ICollection<TicketAssignment> Assignments { get; private set; }
            = new List<TicketAssignment>();

        // Notifications (One-to-Many)
        public ICollection<Notification> Notifications { get; private set; }
            = new List<Notification>();

        // Ticket Rating (One-to-One)
        public TicketRating? Rating { get; private set; }

        // Ticket History (One-to-Many)
        public ICollection<TicketHistory> Histories { get; private set; }
            = new List<TicketHistory>();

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
