using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces;

public interface IPasswordHasher
{
    bool VerifyPassword(UserDto user, string password, string passwordHash);
    string Hash(UserDto user, string password);
}