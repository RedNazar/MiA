using MyWebAPI.Models;
using FluentValidation;
using FluentValidation.AspNetCore;
using MyWebAPI.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApiDocument(settings =>
{
    settings.DocumentName = "v1";
    settings.Title = "Tournament API";
    settings.Version = "v1";
});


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