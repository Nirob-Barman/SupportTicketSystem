using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces
{
    public interface IAuthService
    {
        AuthResponseDto? Login(LoginDto loginDto);
        UserDto? Register(RegisterDto registerDto);
    }
}
