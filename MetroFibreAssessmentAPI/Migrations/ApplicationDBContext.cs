using MetroFibreAssessmentAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace MetroFibreAssessmentAPI.Migrations
{
    public class ApplicationDBContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDBContext()
        {
        }

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {



        }

        public virtual DbSet<ExceptionLog> ExceptionLogs { get; set; }
        public virtual DbSet<Recipes> Recipes { get; set; }
        public virtual DbSet<RecipeIngredients> RecipeIngredients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Recipes>().HasData(
                new Recipes { Id = 1, Name = "Burgers", Feeds = 1 },
                new Recipes { Id = 2, Name = "Pie", Feeds = 1 },
                new Recipes { Id = 3, Name = "Pasta", Feeds = 2 },
                new Recipes { Id = 4, Name = "Salad", Feeds = 3 },
                new Recipes { Id = 5, Name = "Pizza", Feeds = 4 },
                new Recipes { Id = 6, Name = "Sandwich", Feeds = 1 }
                );
            
                modelBuilder.Entity<RecipeIngredients>().HasData(
                    new RecipeIngredients { Id = 1, IngredientName = "Meat", IngredientQTY = 1, RecipesId = 1 },
                    new RecipeIngredients { Id = 2, IngredientName = "Lettuce", IngredientQTY = 1, RecipesId = 1 },
                    new RecipeIngredients { Id = 3, IngredientName = "Tomato", IngredientQTY = 1, RecipesId = 1 },
                    new RecipeIngredients { Id = 4, IngredientName = "Cheese", IngredientQTY = 1, RecipesId = 1 },
                    new RecipeIngredients { Id = 5, IngredientName = "Douhg", IngredientQTY = 1, RecipesId = 1 },

                    new RecipeIngredients { Id = 6, IngredientName = "Meat", IngredientQTY = 2, RecipesId = 2 },
                    new RecipeIngredients { Id = 7, IngredientName = "Dough", IngredientQTY = 2, RecipesId = 2 },

                    new RecipeIngredients { Id = 8, IngredientName = "Cucumber", IngredientQTY = 1, RecipesId = 6 },
                    new RecipeIngredients { Id = 9, IngredientName = "Dough", IngredientQTY = 1, RecipesId = 6 },

                    new RecipeIngredients { Id = 10, IngredientName = "Meat", IngredientQTY = 1, RecipesId = 3 },
                    new RecipeIngredients { Id = 11, IngredientName = "Tomato", IngredientQTY = 1, RecipesId = 3 },
                    new RecipeIngredients { Id = 12, IngredientName = "Cheese", IngredientQTY = 2, RecipesId = 3 },
                    new RecipeIngredients { Id = 13, IngredientName = "Dough", IngredientQTY = 2, RecipesId = 3 },

                    new RecipeIngredients { Id = 14, IngredientName = "Olives", IngredientQTY = 1, RecipesId = 4 },
                    new RecipeIngredients { Id = 15, IngredientName = "Lettuce", IngredientQTY = 2, RecipesId = 4 },
                    new RecipeIngredients { Id = 16, IngredientName = "Tomato", IngredientQTY = 2, RecipesId = 4 },
                    new RecipeIngredients { Id = 17, IngredientName = "Cheese", IngredientQTY = 2, RecipesId = 4 },
                    new RecipeIngredients { Id = 18, IngredientName = "Cucumber", IngredientQTY = 1, RecipesId = 4 },

                    new RecipeIngredients { Id = 19, IngredientName = "Olives", IngredientQTY = 1, RecipesId = 5 },
                    new RecipeIngredients { Id = 20, IngredientName = "Tomato", IngredientQTY = 2, RecipesId = 5 },
                    new RecipeIngredients { Id = 21, IngredientName = "Cheese", IngredientQTY = 3, RecipesId = 5 },
                    new RecipeIngredients { Id = 22, IngredientName = "Dough", IngredientQTY = 3, RecipesId = 5 }
                    );

            base.OnModelCreating(modelBuilder);

        }
        }
    }
