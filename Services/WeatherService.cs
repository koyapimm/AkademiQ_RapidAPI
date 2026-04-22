using System.Text.Json;
using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Models.Weather;
using Microsoft.Extensions.Options;

namespace AkademiQRapidApi.Services;

public sealed class WeatherService : IWeatherService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly HttpClient _http;
    private readonly RapidApiOptions _options;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(HttpClient http, IOptions<RapidApiOptions> options, ILogger<WeatherService> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<WeatherIndexViewModel> GetCityWeatherAsync(
        string? city,
        string? lang = "tr",
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            return new WeatherIndexViewModel
            {
                ApiKeyMissing = true,
                ErrorMessage = "RapidAPI anahtarı ayarlı değil. appsettings / User Secrets bölümüne RapidApi:Key ekleyin.",
                City = (city ?? _options.WeatherDefaultCity ?? "").Trim(),
                Lang = (lang ?? "tr").Trim(),
            };
        }

        var host = string.IsNullOrWhiteSpace(_options.OpenWeatherHost)
            ? "open-weather13.p.rapidapi.com"
            : _options.OpenWeatherHost.Trim();

        var useCity = string.IsNullOrWhiteSpace(city) ? _options.WeatherDefaultCity : city;
        useCity = (useCity ?? "").Trim();
        if (string.IsNullOrEmpty(useCity))
            useCity = "Nazilli";

        var useLang = string.IsNullOrWhiteSpace(lang) ? "tr" : lang.Trim();
        var uri = $"https://{host}/city?city={Uri.EscapeDataString(useCity)}&lang={Uri.EscapeDataString(useLang)}";

        string body;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.TryAddWithoutValidation("x-rapidapi-key", _options.Key);
            request.Headers.TryAddWithoutValidation("x-rapidapi-host", host);

            var response = await _http.SendAsync(request, cancellationToken);
            body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("OpenWeather HTTP {Status}: {Body}", (int)response.StatusCode, Truncate(body, 700));
                return new WeatherIndexViewModel
                {
                    City = useCity,
                    Lang = useLang,
                    ErrorMessage = $"Hava durumu API yanıtı başarısız ({(int)response.StatusCode}).",
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "OpenWeather isteği başarısız.");
            return new WeatherIndexViewModel
            {
                City = useCity,
                Lang = useLang,
                ErrorMessage = "Hava durumu API’sine bağlanılamadı.",
            };
        }

        OpenWeatherCityResponse? payload;
        try
        {
            payload = JsonSerializer.Deserialize<OpenWeatherCityResponse>(body, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "OpenWeather JSON çözülemedi: {Head}", Truncate(body, 900));
            return new WeatherIndexViewModel
            {
                City = useCity,
                Lang = useLang,
                ErrorMessage = "API yanıtı okunamadı (JSON formatı).",
            };
        }

        var first = payload?.Weather is { Count: > 0 } list ? list[0] : null;
        var vm = new WeatherIndexViewModel
        {
            City = payload?.Name?.Trim() is { Length: > 0 } n ? n : useCity,
            Lang = useLang,
            CountryCode = payload?.Sys?.Country?.Trim(),
            Description = first?.Description?.Trim(),
            Icon = first?.Icon?.Trim(),
            TempF = payload?.Main?.Temp,
            FeelsLikeF = payload?.Main?.Feels_Like,
            Humidity = payload?.Main?.Humidity,
            Pressure = payload?.Main?.Pressure,
            WindSpeed = payload?.Wind?.Speed,
            VisibilityMeters = payload?.Visibility,
        };

        if (!vm.HasData)
        {
            _logger.LogWarning("OpenWeather beklenmeyen gövde: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "Hava durumu verisi boş veya beklenmeyen biçimde döndü.";
        }

        return vm;
    }

    private static string Truncate(string? s, int max)
    {
        if (string.IsNullOrEmpty(s))
            return "(boş)";
        return s.Length <= max ? s : s[..max] + "…";
    }
}

