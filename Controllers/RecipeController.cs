using AkademiQRapidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.Controllers;

public class RecipeController : Controller
{
    private readonly ITastyService _tasty;

    public RecipeController(ITastyService tasty)
    {
        _tasty = tasty;
    }

    public async Task<IActionResult> Index(string? tag, int? from, int? size, CancellationToken cancellationToken)
    {
        var vm = await _tasty.GetRandomRecipesAsync(tag, from, size, cancellationToken);
        return View(vm);
    }
}

