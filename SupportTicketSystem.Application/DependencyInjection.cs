using Microsoft.Extensions.DependencyInjection;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Services;

namespace SupportTicketSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserRoleService, UserRoleService>();
        services.AddScoped<ITicketService, TicketService>();
        return services;
    }
}
