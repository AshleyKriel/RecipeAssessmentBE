using MetroFibreAssessmentAPI.Models;

namespace MetroFibreAssessmentAPI.ViewModels
{
    public class RecipiesViewModel
    {
        public string Name { get; set; }
        public int Feeds { get; set; }
        public Dictionary<string, int> Ingredients { get; set; } = new Dictionary<string, int>();
    }
}
