namespace AkademiQRapidApi.Models.Quotes;

public sealed class QuotesIndexViewModel
{
    /// <summary>
    /// API'den çekilen havuz boyutu (rastgele seçim için).
    /// </summary>
    public int PoolSize { get; set; }

    public IReadOnlyList<QuoteDto> Quotes { get; set; } = Array.Empty<QuoteDto>();

    public QuoteDto? Quote { get; set; }

    public bool ApiKeyMissing { get; set; }

    public string? ErrorMessage { get; set; }

    public bool HasQuote => Quote is not null;
}
