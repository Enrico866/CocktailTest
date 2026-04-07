using System.Text.Json.Serialization;

namespace CocktailTest.Model;

public class CocktailDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public string? Thumbnail { get; set; }
}

public class ExternalCocktailDto
{
    [JsonPropertyName("idDrink")]
    public string? idDrink { get; set; }

    [JsonPropertyName("strDrink")]
    public string? strDrink { get; set; }

    [JsonPropertyName("strInstructions")]
    public string? strInstructions { get; set; }

    [JsonPropertyName("strDrinkThumb")]
    public string? strDrinkThumb { get; set; }
}

public class CocktailResponse
{
    [JsonPropertyName("drinks")]
    public List<ExternalCocktailDto>? Drinks { get; set; }
}