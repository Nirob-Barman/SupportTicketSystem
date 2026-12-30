using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Interfaces
{
    public interface IUserRepository
    {
        void CreateUserWithAccount(User user, Account account);
        User UpdateUser(User user);
        bool DeleteUser(User user);
        User? GetUserById(Guid id);
        List<User> GetUsers();
        bool EmailExists(string email);
        User? GetUserByEmail(string email);
        Account? GetEmailAccount(string email);
        bool EmailAccountExists(string email);
    }
}
