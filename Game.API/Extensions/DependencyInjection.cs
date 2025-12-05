using Game.API.Repositories;
using Game.Core.Interfaces;

namespace Game.API.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddGameServices(this IServiceCollection services)
    {
        services.AddScoped<ITaskRepository, MockTaskRepository>();
        return services;
    }
}