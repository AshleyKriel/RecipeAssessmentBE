using System.ComponentModel.DataAnnotations;

namespace MetroFibreAssessmentAPI.Models
{
    public class Recipes
    {
        [Key]

        public int Id { get; set; } 
        public string Name { get; set; }
        public int Feeds { get; set; }

        public virtual List<RecipeIngredients> Ingredients { get; set; }
    }
}
