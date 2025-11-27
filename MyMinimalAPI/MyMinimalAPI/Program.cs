using MyMinimalAPI.Endpoints;
using MyMinimalAPI.Models;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapTournamentsEndpoint();
app.MapPlayerEndpoints();
app.MapTeamEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();