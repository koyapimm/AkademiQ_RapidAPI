using System.Text.Json;
using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Models.Youtube;
using Microsoft.Extensions.Options;

namespace AkademiQRapidApi.Services;

public sealed class YoutubeMp3Service : IYoutubeMp3Service
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly HttpClient _http;
    private readonly RapidApiOptions _options;
    private readonly ILogger<YoutubeMp3Service> _logger;

    public YoutubeMp3Service(HttpClient http, IOptions<RapidApiOptions> options, ILogger<YoutubeMp3Service> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<YoutubeMp3IndexViewModel> ResolveDownloadAsync(
        string? youtubeUrl,
        CancellationToken cancellationToken = default)
    {
        var vm = new YoutubeMp3IndexViewModel { YoutubeUrl = youtubeUrl?.Trim() };

        if (string.IsNullOrWhiteSpace(vm.YoutubeUrl))
            return vm;

        if (!IsProbablyYoutubeWatchOrShortUrl(vm.YoutubeUrl))
        {
            vm.ErrorMessage = "Geçerli bir YouTube bağlantısı girin (youtube.com veya youtu.be).";
            return vm;
        }

        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            vm.ApiKeyMissing = true;
            vm.ErrorMessage = "RapidAPI anahtarı ayarlı değil. appsettings / User Secrets bölümüne RapidApi:Key ekleyin.";
            return vm;
        }

        var host = string.IsNullOrWhiteSpace(_options.YoutubeMp310Host)
            ? "youtube-mp310.p.rapidapi.com"
            : _options.YoutubeMp310Host.Trim();

        var query = Uri.EscapeDataString(vm.YoutubeUrl);
        var uri = $"https://{host}/download/mp3?url={query}";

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
                _logger.LogWarning("youtube-mp310 HTTP {Status}: {Body}", (int)response.StatusCode, Truncate(body, 800));
                vm.ErrorMessage = $"MP3 API yanıtı başarısız ({(int)response.StatusCode}).";
                return vm;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "youtube-mp310 isteği başarısız.");
            vm.ErrorMessage = "MP3 API’sine bağlanılamadı.";
            return vm;
        }

        YoutubeMp3DownloadDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<YoutubeMp3DownloadDto>(body, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "youtube-mp310 JSON çözülemedi: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "API yanıtı okunamadı (JSON formatı).";
            return vm;
        }

        if (dto is null || string.IsNullOrWhiteSpace(dto.DownloadUrl))
        {
            _logger.LogWarning("youtube-mp310 beklenmeyen gövde: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "İndirme bağlantısı dönmedi veya boş.";
            return vm;
        }

        vm.DownloadUrl = dto.DownloadUrl.Trim();
        return vm;
    }

    private static bool IsProbablyYoutubeWatchOrShortUrl(string raw)
    {
        if (!Uri.TryCreate(raw, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
            return false;

        var h = uri.Host.TrimEnd('.').ToLowerInvariant();
        if (h is "youtu.be" or "www.youtu.be")
            return true;
        if (h == "youtube.com" || h == "www.youtube.com" || h == "m.youtube.com" || h == "music.youtube.com")
            return true;
        if (h.EndsWith(".youtube.com", StringComparison.Ordinal))
            return true;

        return false;
    }

    private static string Truncate(string? s, int max)
    {
        if (string.IsNullOrEmpty(s))
            return "(boş)";
        return s.Length <= max ? s : s[..max] + "…";
    }
}
