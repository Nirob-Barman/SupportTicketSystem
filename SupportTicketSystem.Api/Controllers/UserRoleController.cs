using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.Api.Attributes;
using SupportTicketSystem.Api.Extensions;
using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Constants;

namespace SupportTicketSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly IUserRoleService _userRoleService;

        public UserRoleController(IUserRoleService userRoleService)
        {
            _userRoleService = userRoleService;
        }

        [HttpPut("{id:guid}/role")]
        [HasPermission(PermissionNames.RolesManage)]
        public IActionResult UpdateUserRole(
            Guid id,
            [FromBody] UpdateUserRoleDto dto)
        {
            var requestingUserId = User.GetUserId();

            var requestingUserRole = User.GetUserRole();

            var result = _userRoleService.UpdateUserRole(id, requestingUserId, requestingUserRole, dto);

            if (!result)
                return BadRequest("Unable to update user role.");

            return Ok("User role updated successfully.");
        }
    }
}
