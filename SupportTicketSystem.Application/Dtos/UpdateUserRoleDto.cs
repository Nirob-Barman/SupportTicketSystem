using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.Dtos;

public class UpdateUserRoleDto
{
    public required UserRole Role { get; set; }
}
