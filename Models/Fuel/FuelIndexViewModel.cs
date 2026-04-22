namespace AkademiQRapidApi.Models.Fuel;

public sealed class FuelIndexViewModel
{
    public IReadOnlyList<FuelCountryRow> Countries { get; init; } = [];

    public string? ErrorMessage { get; init; }

    public bool ApiKeyMissing { get; init; }

    public bool HasRows => Countries.Count > 0;

    public int ExcludedCount { get; init; }
}

public sealed class FuelCountryRow
{
    public string Country { get; init; } = "";
    public string Currency { get; init; } = "";
    public string DieselDisplay { get; init; } = "";
    public string GasolineDisplay { get; init; } = "";
    public string LpgDisplay { get; init; } = "";
}
