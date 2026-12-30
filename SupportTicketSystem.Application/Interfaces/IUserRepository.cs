using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Interfaces
{
    public interface IUserRepository
    {
        User AddUser(User user);
        User UpdateUser(User user);
        bool DeleteUser(User user);
        User? GetUserById(Guid id);
        List<User> GetUsers();
        User? GetUserByEmail(string email);
        Account? GetEmailAccount(string email);
    }
}
