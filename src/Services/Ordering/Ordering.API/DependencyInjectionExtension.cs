using BuildingBlocks.Exceptions.Handler;
using Carter;
using Ordering.API.Endpoints;

namespace Ordering.API;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddApiService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCarter(null, cfg =>
        {
            cfg.WithModule<CreateOrder>();
            cfg.WithModule<DeleteOrder>();
            cfg.WithModule<GetOrders>();
            cfg.WithModule<GetOrdersByCustomer>();
            cfg.WithModule<GetOrdersByName>();
            cfg.WithModule<UpdateOrder>();
        });

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddHealthChecks().AddSqlServer(configuration.GetConnectionString("Database")!);
        
        return services;
    }

    public static WebApplication UseApiService(this WebApplication app)
    {
        app.MapCarter();
        app.UseExceptionHandler(options => { });
        app.UseHealthChecks("/health");
        return app;
    }
}