using System.Globalization;
using System.Text.Json;
using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Models.Crypto;
using Microsoft.Extensions.Options;

namespace AkademiQRapidApi.Services;

public sealed class CoinRankingService : ICoinRankingService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly HttpClient _http;
    private readonly RapidApiOptions _options;
    private readonly ILogger<CoinRankingService> _logger;

    public CoinRankingService(HttpClient http, IOptions<RapidApiOptions> options, ILogger<CoinRankingService> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<CryptoIndexViewModel> GetTopByMarketCapAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            return new CryptoIndexViewModel
            {
                ApiKeyMissing = true,
                ErrorMessage = "RapidAPI anahtarı ayarlı değil. appsettings / User Secrets bölümüne RapidApi:Key ekleyin.",
            };
        }

        var limit = Math.Clamp(_options.CoinTopListLimit, 1, 50);
        var host = string.IsNullOrWhiteSpace(_options.CoinRankingHost)
            ? "coinranking1.p.rapidapi.com"
            : _options.CoinRankingHost.Trim();

        var baseQs =
            $"referenceCurrencyUuid=yhjMzLPhuIDl&orderBy=marketCap&orderDirection=desc&timePeriod=24h&limit={limit}&offset=0";
        var uriTier1 = $"https://{host}/coins?{baseQs}&tiers%5B%5D=1";
        var uriOpen = $"https://{host}/coins?{baseQs}";

        var r1 = await FetchAsync(host, uriTier1, cancellationToken);
        if (!r1.Ok)
            return r1.ErrorViewModel!;

        CoinRankingCoinListResponse? payload = null;
        string body = r1.Body;
        try
        {
            payload = JsonSerializer.Deserialize<CoinRankingCoinListResponse>(body, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogInformation(ex, "Coinranking tier1 yanıtı JSON olarak çözülemedi; tiersiz istek deneniyor.");
        }

        List<CoinRankingCoinJson>? coins = payload is { Status: "success", Data.Coins: { Count: > 0 } list } ? list : null;

        if (coins is null)
        {
            _logger.LogInformation("Coinranking tier1 listesi boş veya status başarısız; tiersiz tekrar deneniyor.");
            var r2 = await FetchAsync(host, uriOpen, cancellationToken);
            if (!r2.Ok)
                return r2.ErrorViewModel!;

            body = r2.Body;
            try
            {
                payload = JsonSerializer.Deserialize<CoinRankingCoinListResponse>(body, JsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Coinranking JSON çözülemedi. Gövde başı: {Head}", Truncate(body, 800));
                return new CryptoIndexViewModel
                {
                    ErrorMessage =
                        "API yanıtı çözülemedi (JSON formatı). Geliştirme konsolunda ayrıntı günlüğe yazıldı; RapidAPI kotası veya endpoint değişikliği de olabilir.",
                };
            }

            coins = payload is { Status: "success", Data.Coins: { Count: > 0 } list2 } ? list2 : null;
        }

        if (coins is null)
        {
            _logger.LogWarning("Coinranking beklenmeyen gövde: {Head}", Truncate(body, 600));
            return new CryptoIndexViewModel
            {
                ErrorMessage = "Coin listesi boş veya API başarı dışı yanıt döndü (status ≠ success).",
            };
        }

        var rows = new List<CryptoCoinDisplay>(coins.Count);
        foreach (var c in coins)
        {
            var changeStr = c.ChangeAsString();
            rows.Add(new CryptoCoinDisplay
            {
                Rank = c.RankAsInt(),
                Name = c.Name?.Trim() ?? "—",
                Symbol = (c.Symbol ?? "").Trim(),
                IconUrl = string.IsNullOrWhiteSpace(c.IconUrl) ? null : c.IconUrl.Trim(),
                PriceFormatted = FormatPrice(c.PriceAsString()),
                ChangeFormatted = FormatChange(changeStr),
                ChangePositiveOrZero = ParseChangePercent(changeStr) is >= 0,
                MarketCapFormatted = FormatMarketCap(c.MarketCapAsString()),
            });
        }

        return new CryptoIndexViewModel { Coins = rows };
    }

    private async Task<(bool Ok, string Body, CryptoIndexViewModel? ErrorViewModel)> FetchAsync(
        string host,
        string uri,
        CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.TryAddWithoutValidation("x-rapidapi-key", _options.Key);
            request.Headers.TryAddWithoutValidation("x-rapidapi-host", host);

            var response = await _http.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Coinranking HTTP {Status}: {Body}", (int)response.StatusCode, Truncate(body, 500));
                return (false, body,
                    new CryptoIndexViewModel
                    {
                        ErrorMessage =
                            $"Coinranking yanıtı başarısız ({(int)response.StatusCode}). Kota veya anahtar kontrolü yapın.",
                    });
            }

            return (true, body, null);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Coinranking isteği başarısız.");
            return (false, "",
                new CryptoIndexViewModel
                {
                    ErrorMessage = "Coinranking API’sine bağlanılamadı. Ağ veya kota sorunu olabilir.",
                });
        }
    }

    private static string Truncate(string? s, int max)
    {
        if (string.IsNullOrEmpty(s))
            return "(boş)";
        return s.Length <= max ? s : s[..max] + "…";
    }

    private static decimal? ParseChangePercent(string? change)
    {
        if (string.IsNullOrWhiteSpace(change))
            return null;
        return decimal.TryParse(change.Trim().TrimEnd('%'), NumberStyles.Any, CultureInfo.InvariantCulture, out var d)
            ? d
            : null;
    }

    private static string FormatChange(string? change)
    {
        var d = ParseChangePercent(change);
        if (d is null)
            return "—";
        var sign = d > 0 ? "+" : "";
        return sign + d.Value.ToString("0.##", CultureInfo.InvariantCulture) + "%";
    }

    private static string FormatPrice(string? price)
    {
        if (string.IsNullOrWhiteSpace(price))
            return "—";

        if (!decimal.TryParse(price.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
            return price.Trim();

        if (d == 0)
            return "0";

        var abs = Math.Abs(d);
        if (abs >= 1000)
            return d.ToString("N2", CultureInfo.InvariantCulture);
        if (abs >= 1)
            return d.ToString("N4", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.');
        if (abs >= 0.0001m)
            return d.ToString("N8", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.');
        return d.ToString("0.##E+0", CultureInfo.InvariantCulture);
    }

    private static string FormatMarketCap(string? marketCap)
    {
        if (string.IsNullOrWhiteSpace(marketCap))
            return "—";

        if (!decimal.TryParse(marketCap.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var d) || d <= 0)
            return "—";

        const decimal trillion = 1_000_000_000_000m;
        const decimal billion = 1_000_000_000m;
        const decimal million = 1_000_000m;

        if (d >= trillion)
            return (d / trillion).ToString("0.##", CultureInfo.InvariantCulture) + " T $";
        if (d >= billion)
            return (d / billion).ToString("0.##", CultureInfo.InvariantCulture) + " B $";
        if (d >= million)
            return (d / million).ToString("0.##", CultureInfo.InvariantCulture) + " M $";
        return d.ToString("N0", CultureInfo.InvariantCulture) + " $";
    }
}
