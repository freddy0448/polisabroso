using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Polisabroso.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dishes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dishes", x => x.Id);
                    table.CheckConstraint("CK_Dishes_UnitAndPrice", "([Unit] IS NULL AND [UnitPrice] IS NULL) OR ([Unit] IS NOT NULL AND [UnitPrice] IS NOT NULL)");
                    table.CheckConstraint("CK_Dishes_UnitPrice", "[UnitPrice] > 0");
                });

            migrationBuilder.CreateTable(
                name: "FoodServices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodServices", x => x.Id);
                    table.CheckConstraint("CK_FoodServices_Price", "[Price] > 0");
                });

            migrationBuilder.CreateTable(
                name: "FoodServiceComponents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FoodServiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    MinSelections = table.Column<int>(type: "int", nullable: false),
                    MaxSelections = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodServiceComponents", x => x.Id);
                    table.CheckConstraint("CK_FoodServiceComponents_Selections", "[MinSelections] >= 0 AND [MaxSelections] >= 1 AND [MinSelections] <= [MaxSelections]");
                    table.ForeignKey(
                        name: "FK_FoodServiceComponents_FoodServices_FoodServiceId",
                        column: x => x.FoodServiceId,
                        principalTable: "FoodServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ComponentDishes",
                columns: table => new
                {
                    ComponentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DishId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComponentDishes", x => new { x.ComponentId, x.DishId });
                    table.ForeignKey(
                        name: "FK_ComponentDishes_Dishes_DishId",
                        column: x => x.DishId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComponentDishes_FoodServiceComponents_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "FoodServiceComponents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComponentDishes_DishId",
                table: "ComponentDishes",
                column: "DishId");

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_Name",
                table: "Dishes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FoodServiceComponents_FoodServiceId",
                table: "FoodServiceComponents",
                column: "FoodServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodServices_Name",
                table: "FoodServices",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComponentDishes");

            migrationBuilder.DropTable(
                name: "Dishes");

            migrationBuilder.DropTable(
                name: "FoodServiceComponents");

            migrationBuilder.DropTable(
                name: "FoodServices");
        }
    }
}
