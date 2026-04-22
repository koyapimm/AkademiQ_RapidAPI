using System.Text.Json.Serialization;

namespace AkademiQRapidApi.Models.News;

public sealed class NewsTopicArticleDto
{
    public string? Author { get; set; }
    public string? AuthorTopicId { get; set; }
    public long? Date { get; set; }
    public string? Domain { get; set; }
    public string? Image { get; set; }
    public bool? IsVideo { get; set; }
    public string? Link { get; set; }
    public string? Preview { get; set; }
    public string? PubLogo { get; set; }
    public string? PubLogoLarge { get; set; }
    public string? Publisher { get; set; }
    public string? Title { get; set; }
    public string? TopicId { get; set; }

    [JsonPropertyName("relatedArticles")]
    public List<NewsTopicArticleDto>? RelatedArticles { get; set; }
}
