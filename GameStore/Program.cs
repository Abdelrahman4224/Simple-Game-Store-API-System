using GameStore.Dtos;
using GameStore.Data;
using GameStore.EndPoints;


var builder = WebApplication.CreateBuilder(args);
var connString = builder.Configuration.GetConnectionString("GameStore"); //datbase conn, we define the connection string in the appsettings.json, GameStore is the var that stores the conn string also defined in the json
builder.Services.AddSqlite<GameStoreContext>(connString); //sqlite conn
var app = builder.Build();

app.MapGamesEndpoint();
app.MapGenresEndpoints();



await app.MigrateDbAsync();
app.Run();
