using System.Text.Json;
using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Models.Quotes;
using Microsoft.Extensions.Options;

namespace AkademiQRapidApi.Services;

public sealed class QuotesService : IQuotesService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private const int MinCount = 1;
    private const int MaxCount = 100;

    private readonly HttpClient _http;
    private readonly RapidApiOptions _options;
    private readonly ILogger<QuotesService> _logger;

    public QuotesService(HttpClient http, IOptions<RapidApiOptions> options, ILogger<QuotesService> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<QuotesIndexViewModel> GetAllAsync(int? count, CancellationToken cancellationToken = default)
    {
        // UI: tek alıntı gösteriyoruz; count paramı "havuz" boyutu olarak kullanılır.
        var n = count ?? _options.QuotesDefaultCount;
        if (n < MinCount)
            n = MinCount;
        if (n > MaxCount)
            n = MaxCount;

        var vm = new QuotesIndexViewModel { PoolSize = n };

        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            vm.ApiKeyMissing = true;
            vm.ErrorMessage = "RapidAPI anahtarı ayarlı değil. appsettings / User Secrets bölümüne RapidApi:Key ekleyin.";
            return vm;
        }

        var host = string.IsNullOrWhiteSpace(_options.QuotesApi10Host)
            ? "quotes-api10.p.rapidapi.com"
            : _options.QuotesApi10Host.Trim();

        var uri = $"https://{host}/api/quotes/all?count={n}";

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
                _logger.LogWarning("quotes-api10 HTTP {Status}: {Body}", (int)response.StatusCode, Truncate(body, 800));
                vm.ErrorMessage = $"Alıntı API yanıtı başarısız ({(int)response.StatusCode}).";
                return vm;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "quotes-api10 isteği başarısız.");
            vm.ErrorMessage = "Alıntı API’sine bağlanılamadı.";
            return vm;
        }

        List<QuoteDto>? payload;
        try
        {
            payload = JsonSerializer.Deserialize<List<QuoteDto>>(body, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "quotes-api10 JSON çözülemedi: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "API yanıtı okunamadı (JSON formatı).";
            return vm;
        }

        if (payload is not { Count: > 0 })
        {
            _logger.LogWarning("quotes-api10 beklenmeyen gövde: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "Alıntı listesi boş veya beklenmeyen biçimde döndü.";
            return vm;
        }

        // Tek rastgele alıntı seç (geniş gösterim için)
        var pick = payload.Count == 1 ? payload[0] : payload[Random.Shared.Next(payload.Count)];
        vm.Quote = pick;
        return vm;
    }

    private static string Truncate(string? s, int max)
    {
        if (string.IsNullOrEmpty(s))
            return "(boş)";
        return s.Length <= max ? s : s[..max] + "…";
    }
}
