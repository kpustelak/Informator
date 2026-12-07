using FluentValidation;
using Informator.Application.Auth;
using Informator.Application.Workspaces;
using Microsoft.Extensions.DependencyInjection;

namespace Informator.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<AuthService>();
        services.AddScoped<WorkspaceService>();
        return services;
    }
}
