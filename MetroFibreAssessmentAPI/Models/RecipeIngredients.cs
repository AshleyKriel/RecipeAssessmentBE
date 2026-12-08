using System.ComponentModel.DataAnnotations;

namespace MetroFibreAssessmentAPI.Models
{
    public class RecipeIngredients
    {
        [Key]
        public int Id { get; set; }
        public string IngredientName { get; set; }
        public int IngredientQTY { get; set; }
        public int RecipesId { get; set; }



    }
}
