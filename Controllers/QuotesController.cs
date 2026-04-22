using AkademiQRapidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.Controllers;

public class QuotesController : Controller
{
    private readonly IQuotesService _quotes;

    public QuotesController(IQuotesService quotes)
    {
        _quotes = quotes;
    }

    public async Task<IActionResult> Index(int? count, CancellationToken cancellationToken)
    {
        // Varsayılan: geniş havuzdan 1 rastgele alıntı
        var vm = await _quotes.GetAllAsync(count ?? 30, cancellationToken);
        return View(vm);
    }
}
