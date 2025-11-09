using Microsoft.EntityFrameworkCore;

namespace GameStore.Data;

public static class DataExtensions //in order for database to migrate automaticaly not manualy (migration happens as soon as app start)
{
    public static async Task MigrateDbAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var DbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        await DbContext.Database.MigrateAsync();

    }

}
