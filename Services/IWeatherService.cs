using AkademiQRapidApi.Models.Weather;

namespace AkademiQRapidApi.Services;

public interface IWeatherService
{
    Task<WeatherIndexViewModel> GetCityWeatherAsync(string? city, string? lang = "tr", CancellationToken cancellationToken = default);
}

