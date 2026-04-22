using AkademiQRapidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.Controllers;

public class FuelController : Controller
{
    private readonly IGasPriceService _gasPrice;

    public FuelController(IGasPriceService gasPrice)
    {
        _gasPrice = gasPrice;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var vm = await _gasPrice.GetEuropeanCountriesAsync(cancellationToken);
        return View(vm);
    }
}
