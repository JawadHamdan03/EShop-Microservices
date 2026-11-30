using Carter;

namespace Ordering.API;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddApiService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCarter();
        return services;
    }

    public static WebApplication UseApiService(this WebApplication app)
    {
        app.MapCarter();
        
        return app;
    }
}