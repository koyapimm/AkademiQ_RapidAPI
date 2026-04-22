namespace AkademiQRapidApi.Configuration;

public class RapidApiOptions
{
    public const string SectionName = "RapidApi";

    /// <summary>RapidAPI anahtarı (User Secrets veya ortam değişkeni önerilir).</summary>
    public string Key { get; set; } = string.Empty;

    public string CoinRankingHost { get; set; } = "coinranking1.p.rapidapi.com";

    public string GasPriceHost { get; set; } = "gas-price.p.rapidapi.com";

    public string OpenWeatherHost { get; set; } = "open-weather13.p.rapidapi.com";

    public string TastyHost { get; set; } = "tasty.p.rapidapi.com";

    public string NewsApi90Host { get; set; } = "newsapi90.p.rapidapi.com";

    public string Imdb236Host { get; set; } = "imdb236.p.rapidapi.com";

    public string YoutubeMp310Host { get; set; } = "youtube-mp310.p.rapidapi.com";

    public string QuotesApi10Host { get; set; } = "quotes-api10.p.rapidapi.com";

    /// <summary>Varsayılan şehir (TR). Örn: Nazilli</summary>
    public string WeatherDefaultCity { get; set; } = "Nazilli";

    /// <summary>Piyasa değeri sıralı liste için coin sayısı (1–50).</summary>
    public int CoinTopListLimit { get; set; } = 6;

    /// <summary>Tasty tarif listesi için sayfa boyutu.</summary>
    public int TastyListSize { get; set; } = 20;

    /// <summary>Tasty için varsayılan tag (örn: under_30_minutes).</summary>
    public string TastyDefaultTag { get; set; } = "under_30_minutes";

    /// <summary>NewsAPI90 için varsayılan dil (örn: en-US).</summary>
    public string NewsDefaultLanguage { get; set; } = "en-US";

    /// <summary>NewsAPI90 için varsayılan bölge (örn: US).</summary>
    public string NewsDefaultRegion { get; set; } = "US";

    /// <summary>NewsAPI90 topic endpoint slug (örn: latest).</summary>
    public string NewsDefaultTopic { get; set; } = "latest";

    /// <summary>Quotes API10 için alıntı sayısı (1–100).</summary>
    public int QuotesDefaultCount { get; set; } = 10;

    /// <summary>Ana sayfa kontrol paneli önbellek süresi (dakika, 1–1440).</summary>
    public int HomeDashboardCacheMinutes { get; set; } = 10;

    /// <summary>Akaryakıt (/Fuel) API yanıtı önbellek süresi (dakika, 1–1440).</summary>
    public int GasPriceCacheMinutes { get; set; } = 60;
}
