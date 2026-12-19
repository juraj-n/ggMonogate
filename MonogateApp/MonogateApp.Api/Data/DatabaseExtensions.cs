using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace MonogateApp.Api.Data;

public static class DatabaseExtensions
{
    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MonogateDbContext>();
        await db.Database.MigrateAsync();
    }
}