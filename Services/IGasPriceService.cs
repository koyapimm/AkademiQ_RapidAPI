using AkademiQRapidApi.Models.Fuel;

namespace AkademiQRapidApi.Services;

public interface IGasPriceService
{
    Task<FuelIndexViewModel> GetEuropeanCountriesAsync(CancellationToken cancellationToken = default);
}
