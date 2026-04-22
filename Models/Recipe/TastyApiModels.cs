namespace AkademiQRapidApi.Models.Recipe;

public sealed class TastyRecipeListResponse
{
    public int? Count { get; set; }
    public List<TastyRecipeItem>? Results { get; set; }
}

public sealed class TastyRecipeItem
{
    public int? Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Thumbnail_Url { get; set; }
    public int? Total_Time_Minutes { get; set; }
    public string? Yields { get; set; }
    public string? Slug { get; set; }
    public TastyUserRatings? User_Ratings { get; set; }
}

public sealed class TastyUserRatings
{
    public double? Score { get; set; }
    public int? Count_Positive { get; set; }
    public int? Count_Negative { get; set; }
}

