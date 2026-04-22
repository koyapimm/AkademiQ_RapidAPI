using System.Text.Json;
using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Models.Fuel;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace AkademiQRapidApi.Services;

public sealed class GasPriceService : IGasPriceService
{
    private const string EuropeanCountriesCacheKey = "GasPrice:EuropeanCountries";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly HttpClient _http;
    private readonly RapidApiOptions _options;
    private readonly IMemoryCache _cache;
    private readonly ILogger<GasPriceService> _logger;

    public GasPriceService(
        HttpClient http,
        IOptions<RapidApiOptions> options,
        IMemoryCache cache,
        ILogger<GasPriceService> logger)
    {
        _http = http;
        _options = options.Value;
        _cache = cache;
        _logger = logger;
    }

    public async Task<FuelIndexViewModel> GetEuropeanCountriesAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            return new FuelIndexViewModel
            {
                ApiKeyMissing = true,
                ErrorMessage = "RapidAPI anahtarı ayarlı değil. RapidApi:Key ekleyin.",
            };
        }

        if (_cache.TryGetValue(EuropeanCountriesCacheKey, out FuelIndexViewModel? fromCache)
            && fromCache is { HasRows: true }
            && string.IsNullOrEmpty(fromCache.ErrorMessage))
        {
            return fromCache;
        }

        var host = string.IsNullOrWhiteSpace(_options.GasPriceHost)
            ? "gas-price.p.rapidapi.com"
            : _options.GasPriceHost.Trim();

        var uri = $"https://{host}/europeanCountries";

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
                _logger.LogWarning("GasPrice HTTP {Status}: {Body}", (int)response.StatusCode, Truncate(body, 500));
                return new FuelIndexViewModel
                {
                    ErrorMessage = $"Akaryakıt API yanıtı başarısız ({(int)response.StatusCode}).",
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "GasPrice isteği başarısız.");
            return new FuelIndexViewModel
            {
                ErrorMessage = "Akaryakıt API’sine bağlanılamadı.",
            };
        }

        GasPriceEuropeanResponse? payload;
        try
        {
            payload = JsonSerializer.Deserialize<GasPriceEuropeanResponse>(body, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "GasPrice JSON çözülemedi: {Head}", Truncate(body, 600));
            return new FuelIndexViewModel { ErrorMessage = "API yanıtı okunamadı." };
        }

        if (payload is null || !payload.Success || payload.Result is not { Count: > 0 } raw)
        {
            return new FuelIndexViewModel { ErrorMessage = "Liste boş veya API başarısız." };
        }

        var excluded = 0;
        var rows = new List<FuelCountryRow>();
        foreach (var item in raw)
        {
            var country = item.Country?.Trim() ?? "";
            if (ShouldExcludeCountry(country))
            {
                excluded++;
                continue;
            }

            if (!IsLeadingCountry(country))
            {
                excluded++;
                continue;
            }

            rows.Add(new FuelCountryRow
            {
                Country = string.IsNullOrEmpty(country) ? "—" : country,
                Currency = (item.Currency ?? "—").Trim(),
                DieselDisplay = FormatPriceToken(item.Diesel),
                GasolineDisplay = FormatPriceToken(item.Gasoline),
                LpgDisplay = FormatPriceToken(item.Lpg),
            });
        }

        rows.Sort((a, b) => string.Compare(a.Country, b.Country, StringComparison.OrdinalIgnoreCase));

        var result = new FuelIndexViewModel { Countries = rows, ExcludedCount = excluded };

        if (result.HasRows && string.IsNullOrEmpty(result.ErrorMessage))
        {
            var minutes = Math.Clamp(_options.GasPriceCacheMinutes, 1, 1440);
            _cache.Set(EuropeanCountriesCacheKey, result, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(minutes),
            });
        }

        return result;
    }

    private static readonly HashSet<string> LeadingCountries = new(StringComparer.OrdinalIgnoreCase)
    {
        "Germany",
        "France",
        "United Kingdom",
        "Italy",
        "Spain",
        "Netherlands",
        "Belgium",
        "Switzerland",
        "Austria",
        "Sweden",
        "Norway",
        "Denmark",
        "Finland",
        "Ireland",
        "Poland",
        "Portugal",
        "Greece",
        "Czech Republic",
    };

    private static bool IsLeadingCountry(string country)
    {
        if (string.IsNullOrWhiteSpace(country))
            return false;

        var c = country.Trim();
        return LeadingCountries.Contains(c);
    }

    private static bool ShouldExcludeCountry(string country)
    {
        if (string.IsNullOrWhiteSpace(country))
            return true;

        if (country.Equals("Kosovo", StringComparison.OrdinalIgnoreCase))
            return true;

        var u = country.AsSpan().Trim();
        if (u.Equals("U.S.A", StringComparison.OrdinalIgnoreCase) ||
            u.Equals("USA", StringComparison.OrdinalIgnoreCase) ||
            u.Equals("U.S.A.", StringComparison.OrdinalIgnoreCase))
            return true;

        return false;
    }

    private static string FormatPriceToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return "—";
        var t = token.Trim();
        if (t == "-" || t == "–" || t == "—")
            return "—";
        return t;
    }

    private static string Truncate(string? s, int max)
    {
        if (string.IsNullOrEmpty(s))
            return "(boş)";
        return s.Length <= max ? s : s[..max] + "…";
    }
}
