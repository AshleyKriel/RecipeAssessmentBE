using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MetroFibreAssessmentAPI.Migrations
{
    /// <inheritdoc />
    public partial class fix20261208 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 7,
                column: "IngredientName",
                value: "Dough");

            migrationBuilder.UpdateData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 9,
                column: "IngredientName",
                value: "Dough");

            migrationBuilder.UpdateData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 13,
                column: "IngredientName",
                value: "Dough");

            migrationBuilder.UpdateData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 22,
                column: "IngredientName",
                value: "Dough");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 7,
                column: "IngredientName",
                value: "Douhg");

            migrationBuilder.UpdateData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 9,
                column: "IngredientName",
                value: "Douhg");

            migrationBuilder.UpdateData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 13,
                column: "IngredientName",
                value: "Douhg");

            migrationBuilder.UpdateData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 22,
                column: "IngredientName",
                value: "Douhg");
        }
    }
}
