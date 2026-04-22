using AkademiQRapidApi.Models.News;

namespace AkademiQRapidApi.Services;

public interface INewsService
{
    Task<NewsIndexViewModel> GetTopicLatestAsync(
        string? topic,
        string? language,
        string? region,
        CancellationToken cancellationToken = default);
}
