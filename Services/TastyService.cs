using System.Text.Json;
using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Models.Recipe;
using Microsoft.Extensions.Options;

namespace AkademiQRapidApi.Services;

public sealed class TastyService : ITastyService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly HttpClient _http;
    private readonly RapidApiOptions _options;
    private readonly ILogger<TastyService> _logger;

    public TastyService(HttpClient http, IOptions<RapidApiOptions> options, ILogger<TastyService> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<RecipeIndexViewModel> GetRandomRecipesAsync(string? tag, int? from, int? size, CancellationToken cancellationToken = default)
    {
        var vm = new RecipeIndexViewModel
        {
            Tag = string.IsNullOrWhiteSpace(tag) ? (_options.TastyDefaultTag ?? "under_30_minutes") : tag.Trim(),
            From = Math.Max(0, from ?? 0),
            Size = Math.Clamp(size ?? _options.TastyListSize, 1, 50),
        };

        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            vm.ApiKeyMissing = true;
            vm.ErrorMessage = "RapidAPI anahtarı ayarlı değil. appsettings / User Secrets bölümüne RapidApi:Key ekleyin.";
            return vm;
        }

        var host = string.IsNullOrWhiteSpace(_options.TastyHost) ? "tasty.p.rapidapi.com" : _options.TastyHost.Trim();
        var uri =
            $"https://{host}/recipes/list?from={vm.From}&size={vm.Size}&tags={Uri.EscapeDataString(vm.Tag)}";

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
                _logger.LogWarning("Tasty HTTP {Status}: {Body}", (int)response.StatusCode, Truncate(body, 800));
                vm.ErrorMessage = $"Tarif API yanıtı başarısız ({(int)response.StatusCode}).";
                return vm;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Tasty isteği başarısız.");
            vm.ErrorMessage = "Tarif API’sine bağlanılamadı.";
            return vm;
        }

        TastyRecipeListResponse? payload;
        try
        {
            payload = JsonSerializer.Deserialize<TastyRecipeListResponse>(body, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Tasty JSON çözülemedi: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "API yanıtı okunamadı (JSON formatı).";
            return vm;
        }

        if (payload?.Results is not { Count: > 0 } results)
        {
            _logger.LogWarning("Tasty beklenmeyen gövde: {Head}", Truncate(body, 900));
            vm.ErrorMessage = "Tarif listesi boş veya beklenmeyen biçimde döndü.";
            return vm;
        }

        // Listeyi karıştırıp ilk 3'ü seçiyoruz (tekrarsız)
        var picks = PickRandomDistinct(results, 3);
        foreach (var r in picks)
        {
            vm.Recipes.Add(new RecipeCard
            {
                Id = r.Id,
                Name = string.IsNullOrWhiteSpace(r.Name) ? "—" : r.Name.Trim(),
                Description = string.IsNullOrWhiteSpace(r.Description) ? null : r.Description.Trim(),
                ThumbnailUrl = string.IsNullOrWhiteSpace(r.Thumbnail_Url) ? null : r.Thumbnail_Url.Trim(),
                TotalTimeMinutes = r.Total_Time_Minutes,
                Yields = string.IsNullOrWhiteSpace(r.Yields) ? null : r.Yields.Trim(),
                Score = r.User_Ratings?.Score,
                Slug = string.IsNullOrWhiteSpace(r.Slug) ? null : r.Slug.Trim(),
            });
        }

        if (!vm.HasRecipes)
            vm.ErrorMessage = "Rastgele tarif seçilemedi.";

        return vm;
    }

    private static List<TastyRecipeItem> PickRandomDistinct(List<TastyRecipeItem> source, int count)
    {
        if (source.Count <= count)
            return source.ToList();

        // Fisher–Yates shuffle (kısmi) — ilk count kadarını karıştır yeterli
        var copy = source.ToList();
        for (var i = 0; i < count; i++)
        {
            var j = Random.Shared.Next(i, copy.Count);
            (copy[i], copy[j]) = (copy[j], copy[i]);
        }

        return copy.Take(count).ToList();
    }

    private static string Truncate(string? s, int max)
    {
        if (string.IsNullOrEmpty(s))
            return "(boş)";
        return s.Length <= max ? s : s[..max] + "…";
    }
}

