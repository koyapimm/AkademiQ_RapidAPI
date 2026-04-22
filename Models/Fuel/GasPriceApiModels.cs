namespace AkademiQRapidApi.Models.Fuel;

public sealed class GasPriceEuropeanResponse
{
    public bool Success { get; set; }
    public List<GasPriceCountryJson>? Result { get; set; }
}

public sealed class GasPriceCountryJson
{
    public string? Currency { get; set; }
    public string? Lpg { get; set; }
    public string? Diesel { get; set; }
    public string? Gasoline { get; set; }
    public string? Country { get; set; }
}
