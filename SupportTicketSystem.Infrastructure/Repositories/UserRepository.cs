using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Enums;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public void CreateUserWithAccount(User user, Account account)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                _context.Users.Add(user);
                _context.Accounts.Add(account);

                _context.SaveChanges();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public User UpdateUser(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();

            return user;
        }

        public bool DeleteUser(User user)
        {
            var existingUser = _context.Users
                .SingleOrDefault(u => u.Id == user.Id);

            if (existingUser is null)
                return false;

            _context.Users.Remove(existingUser);
            _context.SaveChanges();

            return true;
        }

        public User? GetUserById(Guid id)
        {
            var userQueryable = _context.Users                
                .Where(u => u.Id == id);
            var queryString = userQueryable.ToQueryString();

            return userQueryable.SingleOrDefault();
        }

        public List<User> GetUsers()
        {
            return _context.Users.ToList();
        }

        public bool EmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }

        public User? GetUserByEmail(string email)
        {
            var userQueryable = _context.Users                
                .Where(u => u.Email == email);

            var queryString = userQueryable.ToQueryString();

            return userQueryable.SingleOrDefault();

        }

        public Account? GetEmailAccount(string email)
        {
            return _context.Accounts
                .SingleOrDefault(a =>
                    a.Provider == AccountProvider.Email &&
                    a.ProviderAccountId == email);
        }

        public bool EmailAccountExists(string email)
        {
            return _context.Accounts.Any(a =>
                a.Provider == AccountProvider.Email &&
                a.ProviderAccountId == email);
        }
    }
}