using AkademiQRapidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.Controllers;

public class WeatherController : Controller
{
    private readonly IWeatherService _weather;

    public WeatherController(IWeatherService weather)
    {
        _weather = weather;
    }

    public async Task<IActionResult> Index(string? city, string? lang, CancellationToken cancellationToken)
    {
        var vm = await _weather.GetCityWeatherAsync(city, lang, cancellationToken);
        return View(vm);
    }
}

