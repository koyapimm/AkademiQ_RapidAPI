using AkademiQRapidApi.Models.Crypto;
using AkademiQRapidApi.Models.Movie;
using AkademiQRapidApi.Models.News;
using AkademiQRapidApi.Models.Quotes;
using AkademiQRapidApi.Models.Recipe;
using AkademiQRapidApi.Models.Weather;

namespace AkademiQRapidApi.Models.Home;

public sealed class HomeDashboardViewModel
{
    public WeatherIndexViewModel Weather { get; set; } = new();
    public CryptoIndexViewModel Crypto { get; set; } = new();
    public RecipeIndexViewModel Recipes { get; set; } = new();
    public NewsIndexViewModel News { get; set; } = new();
    public QuotesIndexViewModel Quote { get; set; } = new();
    public MovieIndexViewModel Movies { get; set; } = new();
}

