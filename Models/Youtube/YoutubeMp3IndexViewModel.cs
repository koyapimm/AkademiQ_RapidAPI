namespace AkademiQRapidApi.Models.Youtube;

public sealed class YoutubeMp3IndexViewModel
{
    public string? YoutubeUrl { get; set; }

    public string? DownloadUrl { get; set; }

    public bool ApiKeyMissing { get; set; }

    public string? ErrorMessage { get; set; }

    public bool HasResult => !string.IsNullOrWhiteSpace(DownloadUrl);
}
