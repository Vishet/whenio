using Microsoft.EntityFrameworkCore;
using Whenio.Infrastructure.Data;
using Whenio.Infrastructure.Data.Seeding;

namespace Whenio.Api.Extensions;

public static class DatabaseExtensions
{
    public static async Task SetupDatabase(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync();

        var devSeeder = scope.ServiceProvider.GetRequiredService<DevSeeder>();
        await devSeeder.SeedAsync();
    }
}