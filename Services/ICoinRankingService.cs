using AkademiQRapidApi.Models.Crypto;

namespace AkademiQRapidApi.Services;

public interface ICoinRankingService
{
    Task<CryptoIndexViewModel> GetTopByMarketCapAsync(CancellationToken cancellationToken = default);
}
