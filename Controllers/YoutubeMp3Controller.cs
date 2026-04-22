using AkademiQRapidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.Controllers;

public class YoutubeMp3Controller : Controller
{
    private readonly IYoutubeMp3Service _youtubeMp3;

    public YoutubeMp3Controller(IYoutubeMp3Service youtubeMp3)
    {
        _youtubeMp3 = youtubeMp3;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? url, CancellationToken cancellationToken)
    {
        var vm = await _youtubeMp3.ResolveDownloadAsync(url, cancellationToken);
        return View(vm);
    }
}
