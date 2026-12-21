using SupportTicketSystem.Domain.Common;

namespace SupportTicketSystem.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public bool IsActive { get; private set; }

        private Category()
        {
        }

        public Category(string name, string? description = null)
        {
            Name = name;
            Description = description;
            IsActive = true;
        }

        public void Update(string name, string? description)
        {
            Name = name;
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
