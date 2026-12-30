using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;

namespace SupportTicketSystem.Api.Controllers
{
    // api/users
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(
            IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register([FromBody] RegisterDto registerDto)
        {
            var user = _authService.Register(registerDto);

            if (user is null)
            {
                return Conflict("Email is already registered.");
            }

            return Ok(user);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            var authResponse = _authService.Login(loginDto);

            if(authResponse is null)
            {
                return Unauthorized();
            }

            return Ok(authResponse);
        }

    }
}
