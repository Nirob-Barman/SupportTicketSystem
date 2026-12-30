using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.Services;

public class UserRoleService : IUserRoleService
{
    private readonly IUserRepository _userRepository;

    public UserRoleService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool UpdateUserRole(
        Guid targetUserId,
        Guid requestingUserId,
        UserRole requestingUserRole,
        UpdateUserRoleDto updateUserRoleDto)
    {
        if (!Enum.IsDefined(typeof(UserRole), updateUserRoleDto.Role))
            return false;

        if (targetUserId == requestingUserId)
            return false;

        var targetUser = _userRepository.GetUserById(targetUserId);

        if (targetUser is null)
            return false;

        var currentTargetRole = targetUser.Role;
        var requestedRole = updateUserRoleDto.Role;

        if (currentTargetRole == requestedRole)
            return false;

        if (!CanManageRole(
                requestingUserRole,
                currentTargetRole,
                requestedRole))
            return false;

        targetUser.SetRole(requestedRole);

        _userRepository.UpdateUser(targetUser);

        return true;
    }

    private static bool CanManageRole(
        UserRole requestingUserRole,
        UserRole targetUserRole,
        UserRole requestedRole)
    {
        if (requestingUserRole == UserRole.SuperAdmin)
        {
            return targetUserRole != UserRole.SuperAdmin
                   && requestedRole != UserRole.SuperAdmin;
        }

        if (requestingUserRole == UserRole.Admin)
        {
            return targetUserRole == UserRole.Customer ||
                   targetUserRole == UserRole.SupportAgent
                   ? requestedRole == UserRole.Customer ||
                     requestedRole == UserRole.SupportAgent
                   : false;
        }

        return false;
    }
}