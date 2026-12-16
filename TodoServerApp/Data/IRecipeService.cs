namespace TodoServerApp.Data;

/// <summary>Контракт сервиса рецептов: добавление, редактирование, поиск.</summary>
public interface IRecipeService
{
    Task<List<Recipe>> GetRecipesAsync();
    Task<Recipe?> GetRecipeAsync(int id);
    Task SaveAsync(Recipe recipe);
    Task DeleteAsync(int id);
    Task<List<Recipe>> SearchByIngredientAsync(string ingredientName);
}