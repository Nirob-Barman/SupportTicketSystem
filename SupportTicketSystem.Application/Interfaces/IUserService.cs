using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces
{
    public interface IUserService
    {
        UserDto? CreateUser(CreateUserDto createUserDto);
        UserDto? GetUserById(Guid id);
        UserDto? UpdateUserPhoneNumber(Guid id, string phoneNumber);
        bool DeleteUser(Guid id);
        List<UserDto> GetUsers();
    }
}
