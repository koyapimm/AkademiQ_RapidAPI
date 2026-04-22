using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Models.Home;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Linq;

namespace AkademiQRapidApi.Services;

public sealed class HomeDashboardService : IHomeDashboardService
{
    private const string DashboardCacheKey = "HomeDashboard:v1";

    private readonly IWeatherService _weather;
    private readonly ICoinRankingService _crypto;
    private readonly ITastyService _recipes;
    private readonly INewsService _news;
    private readonly IQuotesService _quotes;
    private readonly IImdbTop250Service _movies;
    private readonly RapidApiOptions _options;
    private readonly IMemoryCache _cache;
    private readonly ILogger<HomeDashboardService> _logger;

    public HomeDashboardService(
        IWeatherService weather,
        ICoinRankingService crypto,
        ITastyService recipes,
        INewsService news,
        IQuotesService quotes,
        IImdbTop250Service movies,
        IOptions<RapidApiOptions> options,
        IMemoryCache cache,
        ILogger<HomeDashboardService> logger)
    {
        _weather = weather;
        _crypto = crypto;
        _recipes = recipes;
        _news = news;
        _quotes = quotes;
        _movies = movies;
        _options = options.Value;
        _cache = cache;
        _logger = logger;
    }

    public async Task<HomeDashboardViewModel> BuildAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(DashboardCacheKey, out HomeDashboardViewModel? cached) && cached is not null)
            return cached;

        var vm = new HomeDashboardViewModel();

        var weatherTask = Safe(async () =>
            await _weather.GetCityWeatherAsync(_options.WeatherDefaultCity, "tr", cancellationToken));

        var cryptoTask = Safe(async () =>
            await _crypto.GetTopByMarketCapAsync(cancellationToken));

        var recipeTask = Safe(async () =>
            await _recipes.GetRandomRecipesAsync(_options.TastyDefaultTag, from: 0, size: 12, cancellationToken));

        var newsTask = Safe(async () =>
            await _news.GetTopicLatestAsync(_options.NewsDefaultTopic, _options.NewsDefaultLanguage, _options.NewsDefaultRegion, cancellationToken));

        var quoteTask = Safe(async () =>
            await _quotes.GetAllAsync(_options.QuotesDefaultCount, cancellationToken));

        var moviesTask = Safe(async () =>
            await _movies.GetTop250Async(cancellationToken));

        await Task.WhenAll(weatherTask, cryptoTask, recipeTask, newsTask, quoteTask, moviesTask);

        vm.Weather = weatherTask.Result ?? vm.Weather;
        vm.Crypto = cryptoTask.Result ?? vm.Crypto;
        vm.Recipes = recipeTask.Result ?? vm.Recipes;
        vm.News = newsTask.Result ?? vm.News;
        vm.Quote = quoteTask.Result ?? vm.Quote;
        vm.Movies = moviesTask.Result ?? vm.Movies;

        if (vm.Crypto.HasCoins)
            vm.Crypto = new()
            {
                ApiKeyMissing = vm.Crypto.ApiKeyMissing,
                ErrorMessage = vm.Crypto.ErrorMessage,
                Coins = vm.Crypto.Coins.Take(6).ToArray(),
            };

        if (vm.News.HasArticles)
            vm.News.Articles = vm.News.Articles.Take(4).ToList();

        if (vm.Recipes.HasRecipes)
            vm.Recipes.Recipes = vm.Recipes.Recipes.Take(4).ToList();

        if (vm.Movies.HasMovies)
            vm.Movies.Movies = vm.Movies.Movies.Take(6).ToArray();

        if (ShouldCacheDashboard(vm))
        {
            var minutes = Math.Clamp(_options.HomeDashboardCacheMinutes, 1, 1440);
            _cache.Set(DashboardCacheKey, vm, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(minutes),
            });
        }

        return vm;

        async Task<T?> Safe<T>(Func<Task<T>> action)
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Dashboard modülü yüklenemedi: {Type}", typeof(T).Name);
                return default;
            }
        }
    }

    private static bool ShouldCacheDashboard(HomeDashboardViewModel vm)
    {
        if (vm.Weather.HasData && string.IsNullOrEmpty(vm.Weather.ErrorMessage))
            return true;
        if (vm.Crypto.HasCoins && string.IsNullOrEmpty(vm.Crypto.ErrorMessage))
            return true;
        if (vm.News.HasArticles && string.IsNullOrEmpty(vm.News.ErrorMessage))
            return true;
        if (vm.Recipes.HasRecipes && string.IsNullOrEmpty(vm.Recipes.ErrorMessage))
            return true;
        if (vm.Quote.HasQuote && string.IsNullOrEmpty(vm.Quote.ErrorMessage))
            return true;
        if (vm.Movies.HasMovies && string.IsNullOrEmpty(vm.Movies.ErrorMessage))
            return true;
        return false;
    }
}
