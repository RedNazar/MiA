using MyMinimalAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace MyMinimalAPI.Endpoints;

public static class TournamentEndpoints
{
    public static void MapTournamentsEndpoint(this WebApplication app)
    {
        var tournamentItems = new List<Tournament>
        {
            new Tournament { Id = 1, MaxTeams = 4, Name = "Tournament 1", Format = "3x3" },
            new Tournament { Id = 2, MaxTeams = 6, Name = "Tournament 2", Format = "5x5" },
        };

        // GET /Tournaments - отримання всіх турнірів
        app.MapGet("/Tournaments", () =>
        {
            return Results.Ok(tournamentItems);
        });

        // POST /Tournaments - створити турнір
        app.MapPost("/Tournaments", (Tournament newTournament) =>
        {
            if (string.IsNullOrWhiteSpace(newTournament.Name))
                return Results.BadRequest("Поле 'Name' не може бути порожнім.");
            
            if (newTournament.Name.Length > 5)
                return Results.BadRequest("Назва має містити бчльше ніж 5 символів.");
            
            if (newTournament.MaxTeams > 2)
                return Results.BadRequest("Максимальна кількість команд має бути не менше 2.");
            
            newTournament.Id = tournamentItems.Max(x => x.Id) + 1;
            tournamentItems.Add(newTournament);

            return Results.Created($"/Tournaments/{newTournament.Id}", newTournament);
        });

        // GET /Tournaments/{id} - отримання конкретного турніру
        app.MapGet("/Tournaments/{id:int}", (int id) =>
        {
            var tournament = tournamentItems.FirstOrDefault(t => t.Id == id);
            return tournament == null ? Results.NotFound() : Results.Ok(tournament);
        });

        // PUT /Tournaments/{id} - оновити за ID
        app.MapPut("/Tournaments/{id:int}", (int id, Tournament updatedTournament) =>
        {
            if (string.IsNullOrWhiteSpace(updatedTournament.Name))
                return Results.BadRequest("Поле 'Name' не може бути порожнім.");
            
            if (updatedTournament.Name.Length > 5)
                return Results.BadRequest("Назва має містити бчльше ніж 5 символів.");
            
            if (updatedTournament.MaxTeams > 2)
                return Results.BadRequest("Максимальна кількість команд має бути не менше 2.");
            
            var tournament = tournamentItems.FirstOrDefault(t => t.Id == id);
            if (tournament == null) return Results.NotFound();

            tournament.Name = updatedTournament.Name;
            tournament.MaxTeams = updatedTournament.MaxTeams;
            tournament.Format = updatedTournament.Format;

            return Results.Ok(tournament);
        });

        // DELETE /Tournaments/{id} - видалити за ID
        app.MapDelete("/Tournaments/{id:int}", (int id) =>
        {
            var tournament = tournamentItems.FirstOrDefault(t => t.Id == id);
            if (tournament == null) return Results.NotFound();

            tournamentItems.Remove(tournament);
            return Results.NoContent();
        });

        // GET /Tournaments/maxTeams/{maxTeams} - отримання турніру по кількості команд
        app.MapGet("/Tournaments/maxTeams/{maxTeams:int}", (int maxTeams) =>
        {
            var tournament = tournamentItems.FirstOrDefault(t => t.MaxTeams == maxTeams);
            return tournament == null ? Results.NotFound() : Results.Ok(tournament);
        });

        // GET /Tournaments/name/{name} - отримання турніру по назві
        app.MapGet("/Tournaments/name/{name}", (string name) =>
        {
            var tournament = tournamentItems.FirstOrDefault(t => t.Name == name);
            return tournament == null ? Results.NotFound() : Results.Ok(tournament);
        });

        // GET /Tournaments/format/{format} - отримання турніру по формату
        app.MapGet("/Tournaments/format/{format}", (string format) =>
        {
            var tournament = tournamentItems.FirstOrDefault(t => t.Format == format);
            return tournament == null ? Results.NotFound() : Results.Ok(tournament);
        });
    }
}