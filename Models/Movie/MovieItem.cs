namespace AkademiQRapidApi.Models.Movie;

public sealed class MovieItem
{
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public string Director { get; set; } = "";
    public string Genre { get; set; } = "";

    /// <summary>IMDb poster URL (API: primaryImage).</summary>
    public string? ImageUrl { get; set; }

    public double? Rating { get; set; }

    /// <summary>IMDb başlık sayfası.</summary>
    public string? DetailUrl { get; set; }
}
