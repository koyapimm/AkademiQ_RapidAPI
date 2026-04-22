using System.Text.Json;
using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Models.Movie;
using Microsoft.Extensions.Options;

namespace AkademiQRapidApi.Services;

public sealed class ImdbTop250Service : IImdbTop250Service
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly HttpClient _http;
    private readonly RapidApiOptions _options;
    private readonly ILogger<ImdbTop250Service> _logger;

    public ImdbTop250Service(HttpClient http, IOptions<RapidApiOptions> options, ILogger<ImdbTop250Service> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<MovieIndexViewModel> GetTop250Async(CancellationToken cancellationToken = default)
    {
        var vm = new MovieIndexViewModel();

        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            vm.ApiKeyMissing = true;
            vm.ErrorMessage = "RapidAPI anahtarı ayarlı değil. appsettings / User Secrets bölümüne RapidApi:Key ekleyin.";
            return vm;
        }

        var host = string.IsNullOrWhiteSpace(_options.Imdb236Host)
            ? "imdb236.p.rapidapi.com"
            : _options.Imdb236Host.Trim();

        var uri = $"https://{host}/api/imdb/top250-movies";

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
                _logger.LogWarning("imdb236 HTTP {Status}: {Body}", (int)response.StatusCode, Truncate(body, 800));
                vm.ErrorMessage = $"Film API yanıtı başarısız ({(int)response.StatusCode}).";
                return vm;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "imdb236 isteği başarısız.");
            vm.ErrorMessage = "Film API’sine bağlanılamadı.";
            return vm;
        }

        List<ImdbTop250MovieDto>? payload;
        try
        {
            payload = JsonSerializer.Deserialize<List<ImdbTop250MovieDto>>(body, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "imdb236 JSON çözülemedi: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "API yanıtı okunamadı (JSON formatı).";
            return vm;
        }

        if (payload is not { Count: > 0 })
        {
            _logger.LogWarning("imdb236 beklenmeyen gövde: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "Film listesi boş veya beklenmeyen biçimde döndü.";
            return vm;
        }

        var list = new List<MovieItem>(payload.Count);
        foreach (var dto in payload)
        {
            var title = string.IsNullOrWhiteSpace(dto.PrimaryTitle)
                ? (dto.OriginalTitle ?? "").Trim()
                : dto.PrimaryTitle.Trim();

            if (string.IsNullOrEmpty(title))
                continue;

            var genre = dto.Genres is { Count: > 0 }
                ? string.Join(" · ", dto.Genres)
                : "—";

            list.Add(new MovieItem
            {
                Title = title,
                Year = dto.StartYear ?? 0,
                Director = "",
                Genre = genre,
                ImageUrl = string.IsNullOrWhiteSpace(dto.PrimaryImage) ? null : dto.PrimaryImage.Trim(),
                Rating = dto.AverageRating,
                DetailUrl = string.IsNullOrWhiteSpace(dto.Url) ? null : dto.Url.Trim(),
            });
        }

        vm.Movies = list;
        return vm;
    }

    private static string Truncate(string? s, int max)
    {
        if (string.IsNullOrEmpty(s))
            return "(boş)";
        return s.Length <= max ? s : s[..max] + "…";
    }
}
