using System.Text.Json;
using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Models.News;
using Microsoft.Extensions.Options;

namespace AkademiQRapidApi.Services;

public sealed class NewsService : INewsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly HttpClient _http;
    private readonly RapidApiOptions _options;
    private readonly ILogger<NewsService> _logger;

    public NewsService(HttpClient http, IOptions<RapidApiOptions> options, ILogger<NewsService> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<NewsIndexViewModel> GetTopicLatestAsync(
        string? topic,
        string? language,
        string? region,
        CancellationToken cancellationToken = default)
    {
        var vm = new NewsIndexViewModel
        {
            Topic = NormalizeSegment(topic, _options.NewsDefaultTopic, "latest"),
            Language = string.IsNullOrWhiteSpace(language)
                ? (_options.NewsDefaultLanguage ?? "en-US").Trim()
                : language.Trim(),
            Region = string.IsNullOrWhiteSpace(region)
                ? (_options.NewsDefaultRegion ?? "US").Trim()
                : region.Trim(),
        };

        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            vm.ApiKeyMissing = true;
            vm.ErrorMessage = "RapidAPI anahtarı ayarlı değil. appsettings / User Secrets bölümüne RapidApi:Key ekleyin.";
            return vm;
        }

        var host = string.IsNullOrWhiteSpace(_options.NewsApi90Host)
            ? "newsapi90.p.rapidapi.com"
            : _options.NewsApi90Host.Trim();

        var uri =
            $"https://{host}/topic/{Uri.EscapeDataString(vm.Topic)}" +
            $"?language={Uri.EscapeDataString(vm.Language)}&region={Uri.EscapeDataString(vm.Region)}";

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
                _logger.LogWarning("NewsAPI90 HTTP {Status}: {Body}", (int)response.StatusCode, Truncate(body, 800));
                vm.ErrorMessage = $"Haber API yanıtı başarısız ({(int)response.StatusCode}).";
                return vm;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "NewsAPI90 isteği başarısız.");
            vm.ErrorMessage = "Haber API’sine bağlanılamadı.";
            return vm;
        }

        List<NewsTopicArticleDto>? payload;
        try
        {
            payload = JsonSerializer.Deserialize<List<NewsTopicArticleDto>>(body, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "NewsAPI90 JSON çözülemedi: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "API yanıtı okunamadı (JSON formatı).";
            return vm;
        }

        if (payload is not { Count: > 0 })
        {
            _logger.LogWarning("NewsAPI90 beklenmeyen gövde: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "Haber listesi boş veya beklenmeyen biçimde döndü.";
            return vm;
        }

        vm.Articles = payload;
        return vm;
    }

    private static string NormalizeSegment(string? value, string? fallback, string hardDefault)
    {
        var v = string.IsNullOrWhiteSpace(value) ? fallback : value;
        v = (v ?? "").Trim();
        if (string.IsNullOrEmpty(v))
            v = hardDefault;

        // Basit güvenlik: yalnızca güvenli slug karakterleri
        foreach (var ch in v)
        {
            if (char.IsLetterOrDigit(ch) || ch is '-' or '_')
                continue;
            return hardDefault;
        }

        return v;
    }

    private static string Truncate(string? s, int max)
    {
        if (string.IsNullOrEmpty(s))
            return "(boş)";
        return s.Length <= max ? s : s[..max] + "…";
    }
}
