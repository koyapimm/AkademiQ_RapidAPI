namespace AkademiQRapidApi.Models.News;

public sealed class NewsIndexViewModel
{
    public bool ApiKeyMissing { get; set; }
    public string? ErrorMessage { get; set; }

    public string Topic { get; set; } = "latest";
    public string Language { get; set; } = "en-US";
    public string Region { get; set; } = "US";

    public List<NewsTopicArticleDto> Articles { get; set; } = [];

    public bool HasArticles => Articles is { Count: > 0 };
}
