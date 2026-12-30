using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.Interfaces;

public interface IUserRoleService
{
    bool UpdateUserRole(
        Guid targetUserId,
        Guid requestingUserId,
        UserRole requestingUserRole,
        UpdateUserRoleDto updateUserRoleDto);
}