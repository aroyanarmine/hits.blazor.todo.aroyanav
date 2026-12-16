using Microsoft.EntityFrameworkCore;

namespace TodoServerApp.Data;
public class RecipeServiceEfCore(IDbContextFactory<ApplicationDbContext> context) : IRecipeService
{
    public async Task<List<Recipe>> GetRecipesAsync()
    {
        await using var ctx = await context.CreateDbContextAsync();
        return await ctx.Recipes.Include(r => r.Ingredients).AsNoTracking().ToListAsync();
    }

    public async Task<Recipe?> GetRecipeAsync(int id)
    {
        await using var ctx = await context.CreateDbContextAsync();
        return await ctx.Recipes.Include(r => r.Ingredients).AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task SaveAsync(Recipe recipe)
    {
        await using var ctx = await context.CreateDbContextAsync();
        if (recipe.Id == 0)
        {
            recipe.CreatedDate = DateTime.Now;
            await ctx.Recipes.AddAsync(recipe);
        }
        else
        {
            ctx.Recipes.Update(recipe);
        }
        await ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var ctx = await context.CreateDbContextAsync();
        var item = await ctx.Recipes.FindAsync(id);
        if (item is not null)
        {
            ctx.Recipes.Remove(item);
            await ctx.SaveChangesAsync();
        }
    }

    public async Task<List<Recipe>> SearchByIngredientAsync(string ingredientName)
    {
        await using var ctx = await context.CreateDbContextAsync();
        return await ctx.Recipes.Include(r => r.Ingredients).AsNoTracking()
            .Where(r => r.Ingredients.Any(i => i.Name != null && i.Name.Contains(ingredientName)))
            .ToListAsync();
    }
}