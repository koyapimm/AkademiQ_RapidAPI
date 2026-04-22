using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AkademiQRapidApi.Models.Crypto;

public sealed class CoinRankingCoinListResponse
{
    public string? Status { get; set; }
    public CoinRankingCoinListData? Data { get; set; }
}

public sealed class CoinRankingCoinListData
{
    public List<CoinRankingCoinJson>? Coins { get; set; }
}

/// <summary>
/// Coinranking / RapidAPI bazen fiyat ve değişimi string, bazen number döndürür; JsonElement ile ikisini de okuruz.
/// </summary>
public sealed class CoinRankingCoinJson
{
    public string? Uuid { get; set; }
    public string? Symbol { get; set; }
    public string? Name { get; set; }
    public string? IconUrl { get; set; }

    public JsonElement Price { get; set; }
    public JsonElement Change { get; set; }
    public JsonElement Rank { get; set; }
    public JsonElement MarketCap { get; set; }

    [JsonPropertyName("24hVolume")]
    public JsonElement Volume24h { get; set; }

    public string? PriceAsString() => JsonValueToDecimalString(Price);
    public string? ChangeAsString() => JsonValueToDecimalString(Change);
    public string? MarketCapAsString() => JsonValueToDecimalString(MarketCap);

    public int RankAsInt()
    {
        if (Rank.ValueKind == JsonValueKind.Number && Rank.TryGetInt32(out var i))
            return i;
        if (Rank.ValueKind == JsonValueKind.String && int.TryParse(Rank.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var j))
            return j;
        return 0;
    }

    private static string? JsonValueToDecimalString(JsonElement el)
    {
        return el.ValueKind switch
        {
            JsonValueKind.Undefined or JsonValueKind.Null => null,
            JsonValueKind.String => el.GetString(),
            JsonValueKind.Number => el.GetRawText(),
            _ => el.GetRawText(),
        };
    }
}
