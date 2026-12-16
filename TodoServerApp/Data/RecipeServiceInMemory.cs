namespace TodoServerApp.Data;

/// <summary>Хранит рецепты в памяти (как в видео 2).</summary>
public class RecipeServiceInMemory : IRecipeService
{
    // static — список общий на всё приложение, иначе данные «исчезали» бы с каждым запросом
    private static readonly List<Recipe> Recipes = new()
    {
        new Recipe
        {
            Id = 1, Name = "Борщ",
            Description = "Классический борщ со свёклой и капустой",
            Ingredients = new List<Ingredient>
            {
                new() { Id = 1, Name = "Свёкла", Quantity = 2, Unit = "шт", RecipeId = 1 },
                new() { Id = 2, Name = "Капуста", Quantity = 300, Unit = "г", RecipeId = 1 },
            }
        },
        new Recipe
        {
            Id = 2, Name = "Оливье",
            Description = "Новогодний салат с картофелем и горошком",
            Ingredients = new List<Ingredient>
            {
                new() { Id = 3, Name = "Картофель", Quantity = 4, Unit = "шт", RecipeId = 2 },
                new() { Id = 4, Name = "Горошек", Quantity = 1, Unit = "банка", RecipeId = 2 },
            }
        },
        new Recipe
        {
            Id = 3, Name = "Блины",
            Description = "Тонкие блины на молоке",
            Ingredients = new List<Ingredient>
            {
                new() { Id = 5, Name = "Молоко", Quantity = 500, Unit = "мл", RecipeId = 3 },
                new() { Id = 6, Name = "Мука", Quantity = 200, Unit = "г", RecipeId = 3 },
            }
        },
        new Recipe
        {
            Id = 4, Name = "Салат Цезарь",
            Description = "Салат с курицей и сухариками",
            Ingredients = new List<Ingredient>
            {
                new() { Id = 7, Name = "Курица", Quantity = 300, Unit = "г", RecipeId = 4 },
                new() { Id = 8, Name = "Салат романо", Quantity = 1, Unit = "уп", RecipeId = 4 },
            }
        },
    };

    public async Task<List<Recipe>> GetRecipesAsync()
    {
        await Task.Delay(300);            // имитация обращения к источнику данных, как в видео
        return await Task.FromResult(Recipes);
    }

    public async Task<Recipe?> GetRecipeAsync(int id)
    {
        await Task.Delay(100);
        return await Task.FromResult(Recipes.FirstOrDefault(r => r.Id == id));
    }

    public async Task SaveAsync(Recipe recipe)
    {
        if (recipe.Id == 0)               // новый рецепт
        {
            recipe.Id = Recipes.Max(r => r.Id) + 1;
            recipe.CreatedDate = DateTime.Now;
            Recipes.Add(recipe);
        }
        else                              // редактирование существующего
        {
            var old = Recipes.First(r => r.Id == recipe.Id);
            old.Name = recipe.Name;
            old.Description = recipe.Description;
            old.PlannedDate = recipe.PlannedDate;
            old.IsCooked = recipe.IsCooked;
        }
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        Recipes.RemoveAll(r => r.Id == id);
        await Task.CompletedTask;
    }

    public async Task<List<Recipe>> SearchByIngredientAsync(string ingredientName)
    {
        await Task.Delay(200);
        return Recipes
            .Where(r => r.Ingredients.Any(i =>
                i.Name != null && i.Name.Contains(ingredientName, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }
}
