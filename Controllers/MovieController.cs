using AkademiQRapidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.Controllers;

public class MovieController : Controller
{
    private readonly IImdbTop250Service _imdb;

    public MovieController(IImdbTop250Service imdb)
    {
        _imdb = imdb;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var vm = await _imdb.GetTop250Async(cancellationToken);
        return View(vm);
    }
}
