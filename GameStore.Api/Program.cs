using GameStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDto> games = new()
{
    new GameDto(1, "The Witcher 3", "RPG", 39.99m, new DateTime(2015, 5, 19)),
    new GameDto(2, "Cyberpunk 2077", "RPG", 59.99m, new DateTime(2020, 12, 10)),
    new GameDto(3, "Minecraft", "Sandbox", 26.95m, new DateTime(2011, 11, 18))
};
app.MapGet("/games", () => games);

app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id));

// POST /games

app.Run();
