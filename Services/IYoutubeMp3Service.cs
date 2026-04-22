using AkademiQRapidApi.Models.Youtube;

namespace AkademiQRapidApi.Services;

public interface IYoutubeMp3Service
{
    Task<YoutubeMp3IndexViewModel> ResolveDownloadAsync(string? youtubeUrl, CancellationToken cancellationToken = default);
}
