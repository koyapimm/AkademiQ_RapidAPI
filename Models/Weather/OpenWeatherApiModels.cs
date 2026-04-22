using System.Text.Json;

namespace AkademiQRapidApi.Models.Weather;

public sealed class OpenWeatherCityResponse
{
    public OpenWeatherCoord? Coord { get; set; }
    public List<OpenWeatherWeather>? Weather { get; set; }
    public OpenWeatherMain? Main { get; set; }
    public int? Visibility { get; set; }
    public OpenWeatherWind? Wind { get; set; }
    public OpenWeatherSys? Sys { get; set; }
    public long? Dt { get; set; }
    public int? Timezone { get; set; }
    public long? Id { get; set; }
    public string? Name { get; set; }
    public JsonElement? Cod { get; set; }
}

public sealed class OpenWeatherCoord
{
    public decimal? Lon { get; set; }
    public decimal? Lat { get; set; }
}

public sealed class OpenWeatherWeather
{
    public int? Id { get; set; }
    public string? Main { get; set; }
    public string? Description { get; set; }
    public string? Icon { get; set; }
}

public sealed class OpenWeatherMain
{
    public decimal? Temp { get; set; }
    public decimal? Feels_Like { get; set; }
    public decimal? Temp_Min { get; set; }
    public decimal? Temp_Max { get; set; }
    public int? Pressure { get; set; }
    public int? Humidity { get; set; }
    public int? Sea_Level { get; set; }
    public int? Grnd_Level { get; set; }
}

public sealed class OpenWeatherWind
{
    public decimal? Speed { get; set; }
    public int? Deg { get; set; }
    public decimal? Gust { get; set; }
}

public sealed class OpenWeatherSys
{
    public string? Country { get; set; }
    public long? Sunrise { get; set; }
    public long? Sunset { get; set; }
}

