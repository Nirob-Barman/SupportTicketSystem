using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces
{
    public interface ITokenService
    {
        (string, DateTime) GetToken(UserDto user);
    }
}
