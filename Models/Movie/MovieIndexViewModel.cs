namespace AkademiQRapidApi.Models.Movie;

public sealed class MovieIndexViewModel
{
    public bool ApiKeyMissing { get; set; }
    public string? ErrorMessage { get; set; }

    public IReadOnlyList<MovieItem> Movies { get; set; } = Array.Empty<MovieItem>();

    public bool HasMovies => Movies is { Count: > 0 };
}
