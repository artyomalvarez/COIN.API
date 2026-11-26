using COIN.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace COIN.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ProyectoService>();
        services.AddScoped<TareaService>();
        return services;
    }
}
