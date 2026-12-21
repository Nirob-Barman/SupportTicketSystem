using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketAssignment : BaseEntity
    {
        public Guid TicketId { get; private set; }

        public Ticket Ticket { get; private set; } = null!;

        public Guid AssignedAgentId { get; private set; }

        public User AssignedAgent { get; private set; } = null!;

        public Guid AssignedById { get; private set; }

        public User AssignedBy { get; private set; } = null!;

        public AssignmentStatus Status { get; private set; }

        public DateTime? AcceptedAt { get; private set; }

        public DateTime? RejectedAt { get; private set; }

        private TicketAssignment()
        {
        }

        public TicketAssignment(
            Guid ticketId,
            Guid assignedAgentId,
            Guid assignedById)
        {
            TicketId = ticketId;
            AssignedAgentId = assignedAgentId;
            AssignedById = assignedById;
            Status = AssignmentStatus.Assigned;
        }

        public void Accept()
        {
            if (Status != AssignmentStatus.Assigned)
                throw new InvalidOperationException(
                    "Only pending assignments can be accepted.");

            Status = AssignmentStatus.Accepted;
            AcceptedAt = DateTime.UtcNow;

            MarkAsUpdated();
        }

        public void Reject()
        {
            if (Status != AssignmentStatus.Assigned)
                throw new InvalidOperationException(
                    "Only pending assignments can be rejected.");

            Status = AssignmentStatus.Rejected;
            RejectedAt = DateTime.UtcNow;

            MarkAsUpdated();
        }

        public void MarkAsReassigned()
        {
            Status = AssignmentStatus.Reassigned;
            MarkAsUpdated();
        }
    }
}
