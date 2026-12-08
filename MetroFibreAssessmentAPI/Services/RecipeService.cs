using MetroFibreAssessmentAPI.Migrations;
using MetroFibreAssessmentAPI.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace MetroFibreAssessmentAPI.Services
{
    public class RecipeService
    {
        private ApplicationDBContext _db;
        private ExceptionLogService _exceptionLogService;

        public RecipeService(ApplicationDBContext dBContext)
        {
            _db = dBContext;
            _exceptionLogService = new ExceptionLogService(_db);
        }


        public async Task<List<RecipiesViewModel>> GetAllRecipies()
        {
            List<RecipiesViewModel> list = new List<RecipiesViewModel>();
            try
            {
                var recipies = await _db.Recipes.Include(x => x.Ingredients).ToListAsync();

                if (recipies != null)
                {
                    foreach (var item in recipies)
                    {
                        RecipiesViewModel viewModel = new RecipiesViewModel();
                        viewModel.Ingredients = new Dictionary<string, int>();

                        viewModel.Name = item.Name;
                        viewModel.Feeds = item.Feeds;
                        if (item.Ingredients != null)
                        {
                            foreach (var i in item.Ingredients)
                            {
                                viewModel.Ingredients.Add(i.IngredientName, i.IngredientQTY);
                            }
                        }

                        list.Add(viewModel);
                    }
                }
            }
            catch (Exception ex)
            {

                await _exceptionLogService.LogException(ex, "RecipeService", "GetAllRecipies");
                throw;
            }

            return list;
        }

        public List<RecipiesViewModel> GetAllRecipiesThatHAsIngredients(List<RecipiesViewModel>  list,Dictionary<string, int> AvailableIngredients)
        {
            List<RecipiesViewModel> recipesThatFit = new List<RecipiesViewModel>();

            foreach (var item in list)
            {
                var canMakeRecipe = true;
                foreach (var ingredient in item.Ingredients)
                {
                    var name = ingredient.Key;
                    if (!AvailableIngredients.TryGetValue(name, out int availableQTY) || availableQTY < ingredient.Value)
                    {
                        canMakeRecipe = false;

                    }
                }
                if (canMakeRecipe)
                {
                    recipesThatFit.Add(item);
                }
            }

            return recipesThatFit;
        }
        public PeopleAndRecipiesViewModel CalculateOptimalCombination(ref int numberOfPeopleFed, ref List<RecipiesViewModel> recipesThatFit, List<RecipiesViewModel> list, Dictionary<string, int> AvailableIngredients, Dictionary<string, int> RecipiesAndQTY)
        {
            var strilHasRecipiesLeft = true;

            while (strilHasRecipiesLeft)
            {

                recipesThatFit = GetAllRecipiesThatHAsIngredients(list, AvailableIngredients);
                if (recipesThatFit.Count > 0)
                {
                    foreach (var recipe in recipesThatFit)
                    {

                        var recipeStillUseable = true;
                        while (recipeStillUseable)
                        {
                            foreach (var ing in recipe.Ingredients)
                            {
                                AvailableIngredients[ing.Key] = AvailableIngredients[ing.Key] - ing.Value;
                            }
                            numberOfPeopleFed = numberOfPeopleFed + recipe.Feeds;
                            if (RecipiesAndQTY.ContainsKey(recipe.Name))
                            {
                                RecipiesAndQTY[recipe.Name] = RecipiesAndQTY[recipe.Name] + 1;
                            }
                            else { RecipiesAndQTY.Add(recipe.Name, 1); }


                            var recipesThatFitCheck = GetAllRecipiesThatHAsIngredients(list, AvailableIngredients);
                            if (recipesThatFitCheck != null && recipesThatFitCheck.Count > 0)
                            {
                                if (recipesThatFitCheck.First() != recipe)
                                {
                                    recipeStillUseable = false;

                                }
                            }
                            else
                            {
                                recipeStillUseable = false;
                            }
                        }
                        if (recipeStillUseable == false)
                        {
                            break;

                        }


                    }
                }
                else
                {
                    var recipesThatStillFitCheck = GetAllRecipiesThatHAsIngredients(list, AvailableIngredients);
                    if (recipesThatStillFitCheck != null && recipesThatStillFitCheck.Count > 0)
                    {
                        if (recipesThatStillFitCheck.Count != recipesThatFit.Count)
                        {
                        }
                    }
                    else
                    {
                        strilHasRecipiesLeft = false;
                    }
                }




            }
            PeopleAndRecipiesViewModel peopleAndRecipiesViewModel = new PeopleAndRecipiesViewModel();
            peopleAndRecipiesViewModel.NumberOfRecipies = new Dictionary<string, int>();
            peopleAndRecipiesViewModel.NumberOfPeopleFed = numberOfPeopleFed;
            peopleAndRecipiesViewModel.NumberOfRecipies = RecipiesAndQTY;
            return peopleAndRecipiesViewModel;
        }

    }
}
