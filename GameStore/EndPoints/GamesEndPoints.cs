using GameStore.Dtos;
using GameStore.Data;
using GameStore.Entities;
using GameStore.Mapping;
using Microsoft.EntityFrameworkCore;
namespace GameStore.EndPoints;


public static class GamesEndPoints //created an endpoints class to collect all endpoins as a clean code 
{
    const string GetGameEndpointName = "GetGame";

    public static RouteGroupBuilder MapGamesEndpoint(this WebApplication app)
    //method to create our endpoints returns routegroupbuilder because we are using a mapgroup to create a group for all endpoints
    //we use asyc and await to creat async functions async is used befoe function name and await is used before the call
    // all this is common and can be reused and tweaked
    {


        var group = app.MapGroup("games").WithParameterValidation();
        //.withparametervalidation is the correct way to validate data this is a package from a website called https://www.nuget.org/ to get a pachage from nugat copy the link and paste it to terminal
        //the package is called MinimalApis.Extensions
        // we can add .WithParameterValidation() to every endpoint but for clean code add it to group var only

        // never forget the db context
        //we select all games and transfer them to list and return them
        group.MapGet("/", async (GameStoreContext dbContext) =>
            await dbContext.Games
                .Include(game => game.Genre)
                .Select(game => game.ToGameSummaryDto())
                .AsNoTracking()
                .ToListAsync());


        //GET

        group.MapGet("/{id}", async (int Id, GameStoreContext dbContext) =>
        {
            Game? game = await dbContext.Games.FindAsync(Id); // we use ? tto declare a variable that can be null or have a value

            return game is null ? Results.NotFound() : Results.Ok(game.ToGameDetailsDto);


        }).WithName(GetGameEndpointName);
        
        //POST
        group.MapPost("/",  async (CreateGameDto newGame , GameStoreContext dbContext) =>
        {

            Game game = newGame.ToEntity();
            
            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();

            
            return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game.ToGameDetailsDto());
        });

        //PUT
        group.MapPut("/{id}", async (int id, UpdateGameDto updatedGame,GameStoreContext dbContext) =>
        {

            var existingGame = await dbContext.Games.FindAsync(id);
            if (existingGame is null)
            {
                return Results.NotFound();
            }

            dbContext.Entry(existingGame).CurrentValues.SetValues(updatedGame.ToEntity(id));
            await dbContext.SaveChangesAsync();

            return Results.NoContent();


        });

        //DELETE
        group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            await dbContext.Games.Where(game => game.Id == id)
            .ExecuteDeleteAsync();

            return Results.NoContent();


        });

        return group;

    }



}