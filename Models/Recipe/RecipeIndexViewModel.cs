namespace AkademiQRapidApi.Models.Recipe;

public sealed class RecipeIndexViewModel
{
    public bool ApiKeyMissing { get; set; }
    public string? ErrorMessage { get; set; }

    public string Tag { get; set; } = "under_30_minutes";
    public int From { get; set; }
    public int Size { get; set; } = 20;

    public List<RecipeCard> Recipes { get; set; } = [];

    public bool HasRecipes => Recipes is { Count: > 0 };
}

public sealed class RecipeCard
{
    public int? Id { get; set; }
    public string Name { get; set; } = "—";
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int? TotalTimeMinutes { get; set; }
    public string? Yields { get; set; }
    public double? Score { get; set; }
    public string? Slug { get; set; }

    public string? TastyUrl => string.IsNullOrWhiteSpace(Slug) ? null : $"https://tasty.co/recipe/{Slug}";
}

