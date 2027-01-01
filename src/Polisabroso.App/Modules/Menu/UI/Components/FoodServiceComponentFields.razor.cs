using System.Globalization;
using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;

namespace Polisabroso.Modules.Menu.UI.Components;

public partial class FoodServiceComponentFields : ComponentBase
{
    private static readonly string[] Fields =
    [
        nameof(SaveFoodServiceComponentRequest.Name),
        nameof(SaveFoodServiceComponentRequest.MinSelections),
        nameof(SaveFoodServiceComponentRequest.MaxSelections),
        nameof(SaveFoodServiceComponentRequest.DishIds)
    ];

    private bool _isPickerOpen;

    [Parameter, EditorRequired] public FoodServiceComponentInput Component { get; set; } = default!;
    [Parameter, EditorRequired] public int Index { get; set; }
    [Parameter, EditorRequired] public FieldErrors Errors { get; set; } = default!;
    [Parameter, EditorRequired] public IReadOnlyList<EligibleDishView> ActiveDishes { get; set; } = [];
    [Parameter] public bool IsFirst { get; set; }
    [Parameter] public bool IsLast { get; set; }

    /// <summary>
    /// Runs after any edit so the page can refresh the preview.
    /// </summary>
    [Parameter] public EventCallback OnChanged { get; set; }

    [Parameter] public EventCallback<int> OnMove { get; set; }
    [Parameter] public EventCallback OnRemove { get; set; }

    private string PickerText => _isPickerOpen ? "Listo" : "Agregar plato";

    // Every component has this button, so its accessible name says which one it belongs to.
    private string PickerLabel => string.IsNullOrWhiteSpace(Component.Name)
        ? PickerText
        : $"{PickerText}, {Component.Name}";

    private IEnumerable<string> Messages => Fields.Select(ErrorFor).OfType<string>();

    protected override void OnInitialized() => _isPickerOpen = Component.Dishes.Count == 0;

    private string Id(string part) => $"component-{Component.Key}-{part}";

    private string? ErrorFor(string field) => Errors[MenuRules.ComponentField(Index, field)];

    private string Invalid(string field) => ErrorFor(field) is null ? "false" : "true";

    private Task ChangeAsync(Action change)
    {
        change();
        return OnChanged.InvokeAsync();
    }

    private Task ToggleAsync(EligibleDishView dish) => ChangeAsync(() =>
    {
        if (Component.Dishes.RemoveAll(chosen => chosen.Id == dish.Id) == 0)
        {
            Component.Dishes.Add(dish);
        }
    });

    private static int? ToNumber(ChangeEventArgs args) =>
        int.TryParse(args.Value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)
            ? number
            : null;
}
