using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Mappings
{
    public static class MappingExtensions
    {
        public static UserDto ToDto(this User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.Phone,                
                Roles = { user.Role.ToString() },
                CreatedAt = user.CreatedAt,
                ModifiedAt = user.UpdatedAt,
                Username = user.Handle
            };
        }

        public static UserDto ToDto(this CreateUserDto user)
        {
            return new UserDto
            {
                Id = Guid.NewGuid(),
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Username = user.Username
            };
        }

        public static TicketDto ToDto(this Ticket ticket)
        {
            return new TicketDto
            {
                Id = ticket.Id,
                UserId = ticket.UserId,
                Title = ticket.Title,
                Description = ticket.Description ?? string.Empty,
                Category = ticket.Category,
                Status = ticket.Status.ToString(),
                Priority = ticket.Priority.ToString(),
                AssignedAgentId = ticket.AssignedAgentId,
                CreatedAt = ticket.CreatedAt
            };
        }
    }
}
