namespace AkademiQRapidApi.Models.Weather;

public sealed class WeatherIndexViewModel
{
    public bool ApiKeyMissing { get; set; }
    public string? ErrorMessage { get; set; }

    public string City { get; set; } = "";
    public string Lang { get; set; } = "tr";

    public string? CountryCode { get; set; }
    public string? Description { get; set; }
    public string? Icon { get; set; }

    public decimal? TempF { get; set; }
    public decimal? FeelsLikeF { get; set; }
    public int? Humidity { get; set; }
    public int? Pressure { get; set; }
    public decimal? WindSpeed { get; set; }
    public int? VisibilityMeters { get; set; }

    public decimal? TempC => TempF is null ? null : (TempF.Value - 32m) * 5m / 9m;
    public decimal? FeelsLikeC => FeelsLikeF is null ? null : (FeelsLikeF.Value - 32m) * 5m / 9m;

    public bool HasData => !string.IsNullOrWhiteSpace(Description) || TempF is not null;
}

