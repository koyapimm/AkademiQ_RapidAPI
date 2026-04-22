namespace AkademiQRapidApi.Models.Movie;

/// <summary>
/// imdb236 RapidAPI <c>/api/imdb/top250-movies</c> yanıt öğesi (gerekli alanlar).
/// </summary>
public sealed class ImdbTop250MovieDto
{
    public string? Id { get; set; }
    public string? Url { get; set; }
    public string? PrimaryTitle { get; set; }
    public string? OriginalTitle { get; set; }
    public int? StartYear { get; set; }
    public List<string>? Genres { get; set; }
    public string? PrimaryImage { get; set; }
    public double? AverageRating { get; set; }
}
