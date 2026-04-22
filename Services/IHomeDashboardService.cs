using AkademiQRapidApi.Models.Home;

namespace AkademiQRapidApi.Services;

public interface IHomeDashboardService
{
    Task<HomeDashboardViewModel> BuildAsync(CancellationToken cancellationToken = default);
}

