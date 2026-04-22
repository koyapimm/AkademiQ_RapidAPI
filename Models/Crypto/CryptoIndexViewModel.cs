namespace AkademiQRapidApi.Models.Crypto;

public sealed class CryptoIndexViewModel
{
    public IReadOnlyList<CryptoCoinDisplay> Coins { get; init; } = [];

    public string? ErrorMessage { get; init; }

    public bool ApiKeyMissing { get; init; }

    public bool HasCoins => Coins.Count > 0;
}

public sealed class CryptoCoinDisplay
{
    public int Rank { get; init; }
    public string Name { get; init; } = "";
    public string Symbol { get; init; } = "";
    public string? IconUrl { get; init; }
    public string PriceFormatted { get; init; } = "";
    public string ChangeFormatted { get; init; } = "";
    public bool ChangePositiveOrZero { get; init; }
    public string MarketCapFormatted { get; init; } = "";
}
