using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Polisabroso.Modules.Menu.Domain;

namespace Polisabroso.Modules.Menu.Internal;

// Keys are generated in code. ValueGeneratedNever makes EF insert children that are added to a tracked parent
// instead of assuming that a populated key already exists in the database.

internal sealed class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.ToTable("Dishes", table =>
        {
            table.HasCheckConstraint("CK_Dishes_UnitAndPrice",
                "([Unit] IS NULL AND [UnitPrice] IS NULL) OR ([Unit] IS NOT NULL AND [UnitPrice] IS NOT NULL)");
            table.HasCheckConstraint("CK_Dishes_UnitPrice", "[UnitPrice] > 0");
        });
        builder.Property(dish => dish.Id).ValueGeneratedNever();
        builder.Property(dish => dish.Name).HasMaxLength(MenuRules.MaxNameLength);
        builder.Property(dish => dish.Unit).HasConversion<string>().HasMaxLength(10);
        builder.Property(dish => dish.UnitPrice).HasPrecision(18, 2);
        builder.HasIndex(dish => dish.Name).IsUnique();
    }
}

internal sealed class FoodServiceConfiguration : IEntityTypeConfiguration<FoodService>
{
    public void Configure(EntityTypeBuilder<FoodService> builder)
    {
        builder.ToTable("FoodServices",
            table => table.HasCheckConstraint("CK_FoodServices_Price", "[Price] > 0"));
        builder.Property(service => service.Id).ValueGeneratedNever();
        builder.Property(service => service.Name).HasMaxLength(MenuRules.MaxNameLength);
        builder.Property(service => service.Price).HasPrecision(18, 2);
        builder.HasIndex(service => service.Name).IsUnique();
        builder.HasMany(service => service.Components).WithOne()
            .HasForeignKey(component => component.FoodServiceId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class FoodServiceComponentConfiguration : IEntityTypeConfiguration<FoodServiceComponent>
{
    public void Configure(EntityTypeBuilder<FoodServiceComponent> builder)
    {
        builder.ToTable("FoodServiceComponents", table => table.HasCheckConstraint(
            "CK_FoodServiceComponents_Selections",
            "[MinSelections] >= 0 AND [MaxSelections] >= 1 AND [MinSelections] <= [MaxSelections]"));
        builder.Property(component => component.Id).ValueGeneratedNever();
        builder.Property(component => component.Name).HasMaxLength(MenuRules.MaxNameLength);
        builder.HasMany(component => component.Dishes).WithOne()
            .HasForeignKey(eligible => eligible.ComponentId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ComponentDishConfiguration : IEntityTypeConfiguration<ComponentDish>
{
    public void Configure(EntityTypeBuilder<ComponentDish> builder)
    {
        builder.ToTable("ComponentDishes");
        builder.HasKey(eligible => new { eligible.ComponentId, eligible.DishId });
        builder.HasOne(eligible => eligible.Dish).WithMany()
            .HasForeignKey(eligible => eligible.DishId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class DailyMenuConfiguration : IEntityTypeConfiguration<DailyMenu>
{
    public void Configure(EntityTypeBuilder<DailyMenu> builder)
    {
        builder.ToTable("DailyMenus");
        builder.HasKey(menu => menu.Date);
        builder.HasMany(menu => menu.Dishes).WithOne()
            .HasForeignKey(entry => entry.Date).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class DailyMenuDishConfiguration : IEntityTypeConfiguration<DailyMenuDish>
{
    public void Configure(EntityTypeBuilder<DailyMenuDish> builder)
    {
        builder.ToTable("DailyMenuDishes");
        builder.HasKey(entry => new { entry.Date, entry.DishId });
        builder.HasOne(entry => entry.Dish).WithMany()
            .HasForeignKey(entry => entry.DishId).OnDelete(DeleteBehavior.Restrict);
    }
}
