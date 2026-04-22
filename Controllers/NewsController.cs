using AkademiQRapidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.Controllers;

public class NewsController : Controller
{
    private readonly INewsService _news;

    public NewsController(INewsService news)
    {
        _news = news;
    }

    public async Task<IActionResult> Index(string? topic, string? language, string? region, CancellationToken cancellationToken)
    {
        var vm = await _news.GetTopicLatestAsync(topic, language, region, cancellationToken);
        return View(vm);
    }
}
