using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SupportTicketSystem.Api.Configurations;
using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Enums;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Api.Data;

public class SuperAdminSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        IOptions<SuperAdminSettings> options)
    {
        using var scope = services.CreateScope();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILogger<SuperAdminSeeder>>();

        var settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.Email))
        {
            logger.LogWarning(
                "SuperAdmin email is not configured. Skipping seeding.");
            return;
        }

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var email = settings.Email.Trim();

        var existingUser = await context.Users.SingleOrDefaultAsync(u => u.Email == email);

        if (existingUser is not null)
        {
            logger.LogInformation("SuperAdmin {Email} already exists. Skipping creation.", email);
            return;
        }

        if (string.IsNullOrWhiteSpace(settings.Password) ||
            string.IsNullOrWhiteSpace(settings.FirstName) ||
            string.IsNullOrWhiteSpace(settings.LastName) ||
            string.IsNullOrWhiteSpace(settings.Handle))
        {
            logger.LogError("SuperAdmin configuration is incomplete. Check Password, FirstName, LastName and Handle.");
            return;
        }
        
        var user = new User(
            firstName: settings.FirstName.Trim(),
            lastName: settings.LastName.Trim(),
            handle: settings.Handle.Trim(),
            email: email,
            phone: settings.Phone);

        user.SetRole(UserRole.SuperAdmin);

        if (user.Id == Guid.Empty)
        {
            throw new InvalidOperationException("User ID was not generated.");
        }

        var userDto = new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email
        };

        var passwordHash = passwordHasher.Hash(userDto, settings.Password);

        var account = new Account(user.Id, AccountProvider.Email, email, passwordHash);

        logger.LogInformation("New User ID: {UserId}", user.Id);

        logger.LogInformation("New Account ID: {AccountId}", account.Id);

        logger.LogInformation("Account UserId: {AccountUserId}", account.UserId);

        if (account.UserId == Guid.Empty || account.UserId != user.Id)
        {
            throw new InvalidOperationException("Account.UserId does not match User.Id.");
        }

        context.Users.Add(user);
        context.Accounts.Add(account);

        await context.SaveChangesAsync();

        logger.LogInformation("SuperAdmin created successfully. UserId: {UserId}, AccountId: {AccountId}", user.Id, account.Id);
    }
}