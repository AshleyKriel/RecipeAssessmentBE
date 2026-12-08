using Azure;
using MetroFibreAssessmentAPI.Migrations;
using MetroFibreAssessmentAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MetroFibreAssessmentAPI.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace MetroFibreAssessmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeController : ControllerBase
    {
        private ApplicationDBContext _db;
        private RecipeService _recipeService;
        private ExceptionLogService _exceptionLogService;


        public RecipeController(ApplicationDBContext dBContext)
        {
            _db = dBContext;
            _exceptionLogService = new ExceptionLogService(_db);
            _recipeService = new RecipeService(_db);
        }


        [HttpGet]
        [Route("GetAllRecipes")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllRecipes()
        {
            try
            {
                var list = await _recipeService.GetAllRecipies();
                return Ok(list);
            }
            catch (Exception ex)
            {

                await _exceptionLogService.LogException(ex, "RecipeController", "GetAllRecipes");
                return StatusCode(StatusCodes.Status500InternalServerError, new ViewModels.Response { Status = "Error", Message = "Something went wrong, please try again later. If this problem persists, please contact the system administrators." });

            }
        }

        [HttpPost]
        [Route("GetOptimalRecipies")]
        [AllowAnonymous]
        public async Task<IActionResult> GetOptimalRecipies([FromBody] List<RecipeIngredientsViewModel> ingredients)
        {
            try
            {
                var numberOfPeopleFed = 0;
                List<RecipiesViewModel> recipesThatFit = new List<RecipiesViewModel>();

                var list = (await _recipeService.GetAllRecipies()).OrderByDescending(x => x.Feeds).ToList();

                var AvailableIngredients = new Dictionary<string, int>();
                var RecipiesAndQTY = new Dictionary<string, int>();


                foreach (var item in ingredients)
                {
                    AvailableIngredients.Add(item.IngredientName, item.IngredientQTY);
                }

                PeopleAndRecipiesViewModel peopleAndRecipiesViewModel =_recipeService.CalculateOptimalCombination(ref numberOfPeopleFed, ref recipesThatFit, list, AvailableIngredients, RecipiesAndQTY);
                return Ok(peopleAndRecipiesViewModel);
            }
            catch (Exception ex)
            {

                await _exceptionLogService.LogException(ex, "RecipeController", "GetOptimalRecipies");
                return StatusCode(StatusCodes.Status500InternalServerError, new ViewModels.Response { Status = "Error", Message = "Something went wrong, please try again later. If this problem persists, please contact the system administrators." });

            }
        }

       

    }
}
