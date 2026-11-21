using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Ordering.Infrastructure.Data.Extensions;

public static class DatabaseExtensions 
{
    public static async Task InitiliseDatabaseAsync(this WebApplication app)
    {

        using var scope = app.Services.CreateScope();

        var context =  scope.ServiceProvider.GetService<ApplicationDbContext>();

         context.Database.MigrateAsync().GetAwaiter().GetResult();
    }
}