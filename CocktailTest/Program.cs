using CocktailTest.Service;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Configurazione Standard Protocol (Swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<CocktailService>(c => 
    c.BaseAddress = new Uri("https://www.thecocktaildb.com/api/json/v1/1/"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var cocktails = app.MapGroup("/cocktails");

// 1. Cercare per prima lettera
cocktails.MapGet("/search/{letter}", async (string letter, CocktailService service) => 
{
    // Passiamo il primo carattere al servizio
    var result = await service.SearchByFirstLetter(letter[0]);
    return Results.Ok(result);
});

app.MapGet("/test-alive", () => "OK");

app.Run();

public partial class Program { }