using SupportTicketSystem.Domain.Common;

namespace SupportTicketSystem.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public bool IsActive { get; private set; }

        // Navigation Properties
        public ICollection<Ticket> Tickets { get; private set; }
            = new List<Ticket>();

        private Category()
        {
        }

        public Category(string name, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Category name is required.", nameof(name));

            Name = name.Trim();
            Description = description;
            IsActive = true;
        }

        public void Update(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Category name is required.", nameof(name));

            Name = name.Trim();
            Description = description;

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
