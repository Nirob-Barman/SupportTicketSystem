using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; private set; } = string.Empty;

        public string LastName { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public string? PhoneNumber { get; private set; }

        public string? ProfileImageUrl { get; private set; }

        public UserRole Role { get; private set; }

        public bool IsActive { get; private set; } = true;

        // Navigation Properties

        // Tickets created by this user (Customer)
        public ICollection<Ticket> CreatedTickets { get; private set; }
            = new List<Ticket>();

        // Tickets currently assigned to this user (Support Agent)
        public ICollection<Ticket> AssignedTickets { get; private set; }
            = new List<Ticket>();

        // Replies sent by this user
        public ICollection<TicketReply> TicketReplies { get; private set; }
            = new List<TicketReply>();

        // Attachments uploaded by this user
        public ICollection<Attachment> UploadedAttachments { get; private set; }
            = new List<Attachment>();

        // Assignments where this user is the assigned agent
        public ICollection<TicketAssignment> AgentAssignments { get; private set; }
            = new List<TicketAssignment>();

        // Assignments created by this user (Admin or Agent)
        public ICollection<TicketAssignment> CreatedAssignments { get; private set; }
            = new List<TicketAssignment>();

        // Notifications received by this user
        public ICollection<Notification> Notifications { get; private set; }
            = new List<Notification>();

        // Ratings submitted by this user
        public ICollection<TicketRating> TicketRatings { get; private set; }
            = new List<TicketRating>();

        // Ticket history changes made by this user
        public ICollection<TicketHistory> TicketHistories { get; private set; }
            = new List<TicketHistory>();


        private User()
        {
        }

        public User(
            string firstName,
            string lastName,
            string email,
            string passwordHash,
            UserRole role)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
        }

        public void UpdateProfile(
            string firstName,
            string lastName,
            string? phoneNumber,
            string? profileImageUrl)
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            ProfileImageUrl = profileImageUrl;

            MarkAsUpdated();
        }

        public void ChangePassword(string passwordHash)
        {
            PasswordHash = passwordHash;
            MarkAsUpdated();
        }

        public void Deactivate()
        {
            IsActive = false;
            MarkAsUpdated();
        }

        public void Activate()
        {
            IsActive = true;
            MarkAsUpdated();
        }
    }
}
