namespace TodoServerApp.Data
{
    public class Recipe
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? PlannedDate { get; set; }

        public bool IsCooked { get; set; }

        public List<Ingredient> Ingredients { get; set; } = new();
    }
}
