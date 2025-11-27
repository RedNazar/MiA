using MyWebAPIMongoDB.Models;
using FluentValidation;
using MyWebAPIMongoDB.Validators;
using MyWebAPIMongoDB.Repositories.Interfaces;
using MyWebAPIMongoDB.Repositories.Implementations;
using MyWebAPIMongoDB.Services.Interfaces;
using MyWebAPIMongoDB.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddOpenApiDocument(settings =>
{
    settings.DocumentName = "v1";
    settings.Title = "Tournament API";
    settings.Version = "v1";
});

builder.Services.AddScoped<ITournamentRepository, TournamentRepository>();
builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();

builder.Services.AddScoped<ITournamentService, TournamentService>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi(settings =>
    {
        settings.Path = "/openapi/v1.json";
    });
    
    app.UseSwaggerUi(c =>
    {
        c.Path = "/swagger";
        c.DocumentPath = "/openapi/v1.json";
    });
}

app.UseAuthorization();

app.MapControllers();

app.Run();