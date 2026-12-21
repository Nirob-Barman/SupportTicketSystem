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
