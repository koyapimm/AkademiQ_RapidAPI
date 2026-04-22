using AkademiQRapidApi.Models.Recipe;

namespace AkademiQRapidApi.Services;

public interface ITastyService
{
    Task<RecipeIndexViewModel> GetRandomRecipesAsync(string? tag, int? from, int? size, CancellationToken cancellationToken = default);
}

