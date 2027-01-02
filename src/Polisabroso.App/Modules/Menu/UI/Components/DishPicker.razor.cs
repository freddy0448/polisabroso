using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI.Components;

/// <summary>
/// Chooses several dishes at once to put on a daily menu.
/// </summary>
public partial class DishPicker : ComponentBase
{
    private readonly HashSet<Guid> _selectedIds = [];
    private SearchField _searchField = default!;
    private string _search = string.Empty;
    private bool _isAdding;

    /// <summary>
    /// The dishes that can still be added.
    /// </summary>
    [Parameter, EditorRequired] public IReadOnlyList<DishView> Dishes { get; set; } = [];

    [Parameter] public EventCallback<IReadOnlyList<DishView>> OnAdd { get; set; }
    [Parameter] public EventCallback OnClose { get; set; }

    private IEnumerable<DishView> VisibleDishes => Dishes.Where(dish => CatalogSearch.Matches(dish.Name, _search));

    /// <summary>
    /// Includes chosen dishes that the current search hides.
    /// </summary>
    private List<DishView> Selected => [.. Dishes.Where(dish => _selectedIds.Contains(dish.Id))];

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await _searchField.FocusAsync();
        }
    }

    private void Select(Guid dishId, bool isSelected)
    {
        if (isSelected)
        {
            _selectedIds.Add(dishId);
        }
        else
        {
            _selectedIds.Remove(dishId);
        }
    }

    private async Task AddAsync()
    {
        _isAdding = true;
        try
        {
            await OnAdd.InvokeAsync(Selected);
        }
        finally
        {
            _isAdding = false;
        }
    }
}
