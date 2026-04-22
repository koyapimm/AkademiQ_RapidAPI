using AkademiQRapidApi.Models.Movie;

namespace AkademiQRapidApi.Services;

public interface IImdbTop250Service
{
    Task<MovieIndexViewModel> GetTop250Async(CancellationToken cancellationToken = default);
}
