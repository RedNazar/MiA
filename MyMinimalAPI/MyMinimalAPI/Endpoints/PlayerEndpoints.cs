namespace MyMinimalAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

public static class PlayerEndpoints
{
    public static void MapPlayerEndpoints(this WebApplication app)
    {
        var playerItems = new List<Player>()
        {
            new Player { Id = 1, Name = "Player1" },
            new Player { Id = 2, Name = "Player2" },
            new Player { Id = 3, Name = "Player3" },
            new Player { Id = 4, Name = "Player4" },
            new Player { Id = 5, Name = "Player5" },
        };
        //GET /Players - отримати всіх гравців
        app.MapGet("/Players", () =>
        {
            return Results.Ok(playerItems);
        });
        //POST /Players - додати гравця
        app.MapPost("/Players", (Player  newPlayer) =>
        {
            if (string.IsNullOrWhiteSpace(newPlayer.Name))
                return Results.BadRequest("Поле 'Name' не може бути порожнім.");
            
            if (newPlayer.Name.Length > 3)
                return Results.BadRequest("Назва має містити бчльше ніж 3 символів.");
            
            newPlayer.Id = playerItems.Max(x => x.Id) + 1;
            playerItems.Add(newPlayer);
            
            return Results.Created($"/Players/{newPlayer.Id}", newPlayer);
        });
        
        
        //GET /Players/id/{id} - отримати за ID
        app.MapGet("/Players/{id:int}", (int id) =>
        {
            var player = playerItems.FirstOrDefault(x => x.Id == id);
            return player == null ? Results.NotFound() : Results.Ok(player);
        });
        // PUT /Players/id/{id} - оновити за ID
        app.MapPut("/Players/id/{id:int}", (int id, Player updatedPlayer) =>
        {
            if (string.IsNullOrWhiteSpace(updatedPlayer.Name))
                return Results.BadRequest("Поле 'Name' не може бути порожнім.");
            
            if (updatedPlayer.Name.Length > 3)
                return Results.BadRequest("Назва має містити бчльше ніж 3 символів.");
            
            var player = playerItems.FirstOrDefault(t => t.Id == id);
            if (player == null) return Results.NotFound();

            player.Name = updatedPlayer.Name;

            return Results.Ok(player);
        });

        // DELETE /Players/id/{id} - видалити за ID (додайте, якщо потрібно)
        app.MapDelete("/Players/id/{id:int}", (int id) =>
        {
            var player = playerItems.FirstOrDefault(t => t.Id == id);
            if (player == null) return Results.NotFound();

            playerItems.Remove(player);
            return Results.NoContent();
        });
        
        
        // GET /Players/Name/{name} - отримати за назвою
        app.MapGet("/Players/name/{name}", (string name) =>
        {
            var player = playerItems.FirstOrDefault(x => x.Name == name);
            return player == null ? Results.NotFound() : Results.Ok(player);
        });
    }
}