using CocktailTest.Model;
using System.Net.Http.Json;

namespace CocktailTest.Service;

public class CocktailService
{
    private readonly HttpClient _httpClient;

    public CocktailService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CocktailDto>> SearchByFirstLetter(char letter)
    {
        var response = await _httpClient.GetFromJsonAsync<CocktailResponse>($"search.php?f={letter}");
        
        if (response?.Drinks == null) return new List<CocktailDto>();

        return response.Drinks.Select(d => new CocktailDto
        {
            Id = d.idDrink ?? "", 
            Name = d.strDrink ?? "",
            Instructions = d.strInstructions,
            Thumbnail = d.strDrinkThumb
        }).ToList();
    }
}