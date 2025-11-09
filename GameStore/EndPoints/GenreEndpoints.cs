using GameStore.Data;
using GameStore.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.EndPoints;

public static class GenreEndpoints
{

    
    //endpoint for genres we create an endpoint for every enity

    public static RouteGroupBuilder MapGenresEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("genres");

        group.MapGet("/", async (GameStoreContext dbContext) =>
        await dbContext.Genre
        .Select(genre => genre.ToDto())
        .AsNoTracking()
        .ToListAsync());

        return group;

    }






}
