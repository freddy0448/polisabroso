using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Polisabroso.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDailyMenu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DailyMenus",
                columns: table => new
                {
                    Date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyMenus", x => x.Date);
                });

            migrationBuilder.CreateTable(
                name: "DailyMenuDishes",
                columns: table => new
                {
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    DishId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyMenuDishes", x => new { x.Date, x.DishId });
                    table.ForeignKey(
                        name: "FK_DailyMenuDishes_DailyMenus_Date",
                        column: x => x.Date,
                        principalTable: "DailyMenus",
                        principalColumn: "Date",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DailyMenuDishes_Dishes_DishId",
                        column: x => x.DishId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyMenuDishes_DishId",
                table: "DailyMenuDishes",
                column: "DishId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyMenuDishes");

            migrationBuilder.DropTable(
                name: "DailyMenus");
        }
    }
}
