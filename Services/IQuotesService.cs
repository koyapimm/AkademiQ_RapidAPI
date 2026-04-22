using AkademiQRapidApi.Models.Quotes;

namespace AkademiQRapidApi.Services;

public interface IQuotesService
{
    Task<QuotesIndexViewModel> GetAllAsync(int? count, CancellationToken cancellationToken = default);
}
