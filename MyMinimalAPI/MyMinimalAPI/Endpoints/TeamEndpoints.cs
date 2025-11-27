using MyMinimalAPI.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MyMinimalAPI.Endpoints;

public static class TeamEndpoints
{
    public static void MapTeamEndpoints(this WebApplication app)
    {
        var teamItems = new List<Team>()
        {
            new Team { Id = 1, Name = "Team 1", MaxPlayers = 5 },
            new Team { Id = 2, Name = "Team 2", MaxPlayers = 11 },
        };

        // GET /Teams - всі команди
        app.MapGet("/Teams", () =>
        {
            return Results.Ok(teamItems);
        });
        // POST /Teams - добавити команду
        app.MapPost("/Teams", (Team  newTeam) =>
        {
            if (string.IsNullOrWhiteSpace(newTeam.Name))
                return Results.BadRequest("Поле 'Name' не може бути порожнім.");
            
            if (newTeam.Name.Length > 5)
                return Results.BadRequest("Назва має містити бчльше ніж 5 символів.");
            
            if (newTeam.MaxPlayers > 3)
                return Results.BadRequest("Максимальна кількість команд має бути не менше 3.");
            
            newTeam.Id = teamItems.Max(x => x.Id) + 1;
            teamItems.Add(newTeam);
            
            return Results.Created($"/Players/{newTeam.Id}", newTeam);
        });
        
        
        //GET /Teams/id/{id} - отримати за ID
        app.MapGet("/Teams/{id:int}", (int id) =>
        {
            var team = teamItems.FirstOrDefault(x => x.Id == id);
            return team == null ? Results.NotFound() : Results.Ok(team);
        });
        // PUT /Teams/id/{id} - оновити за ID
        app.MapPut("/Teams/id/{id:int}", (int id, Team updatedTeam) =>
        {
            
            if (string.IsNullOrWhiteSpace(updatedTeam.Name))
                return Results.BadRequest("Поле 'Name' не може бути порожнім.");
            
            if (updatedTeam.Name.Length > 5)
                return Results.BadRequest("Назва має містити бчльше ніж 5 символів.");
            
            if (updatedTeam.MaxPlayers > 3)
                return Results.BadRequest("Максимальна кількість команд має бути не менше 3.");
            
            var team = teamItems.FirstOrDefault(t => t.Id == id);
            if (team == null) return Results.NotFound();

            team.Name = updatedTeam.Name;

            return Results.Ok(team);
        });
        // DELETE /Teams/id/{id} - видалити за ID
        app.MapDelete("/Teams/id/{id:int}", (int id) =>
        {
            var team = teamItems.FirstOrDefault(t => t.Id == id);
            if (team == null) return Results.NotFound();

            teamItems.Remove(team);
            return Results.NoContent();
        });
        
        // GET /Teams/Name/{name} - отримати за назвою
        app.MapGet("/Teams/name/{name}", (string name) =>
        {
            var team = teamItems.FirstOrDefault(x => x.Name == name);
            return team == null ? Results.NotFound() : Results.Ok(team);
        });
        
        // GET /Teams/MaxPlayer/{maxPlayer} - отримати за Max
        app.MapGet("/Teams/MaxPlayers/{MaxPlayers:int}", (int maxPlayers) =>
        {
            var teams = teamItems.Where(x => x.MaxPlayers == maxPlayers).ToList();
            return teams.Any() ? Results.Ok(teams) : Results.NotFound();
        });
    }
}