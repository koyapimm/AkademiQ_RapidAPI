using AkademiQRapidApi.Models.Crypto;
using AkademiQRapidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.Controllers;

public class CryptoController : Controller
{
    private readonly ICoinRankingService _coinRanking;

    public CryptoController(ICoinRankingService coinRanking)
    {
        _coinRanking = coinRanking;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var vm = await _coinRanking.GetTopByMarketCapAsync(cancellationToken);
        return View(vm);
    }
}
