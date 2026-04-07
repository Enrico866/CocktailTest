using CocktailTest.Model; // Fondamentale per vedere CocktailDto
using CocktailTest;       // Fondamentale per vedere la classe Program
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;
using Microsoft.AspNetCore.Hosting;

namespace CocktailUnitTest;

public class CocktailApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CocktailApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetByLetter_ShouldReturnSuccess()
    {
        var response = await _client.GetAsync("/cocktails/search/m");

        // Se l'API restituisce 500, vogliamo vedere perché
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Build OK ma errore Runtime: {error}");
        }

        var cocktails = await response.Content.ReadFromJsonAsync<List<CocktailDto>>();

        cocktails.Should().NotBeNull();
        cocktails.Should().NotBeEmpty();
    }
}