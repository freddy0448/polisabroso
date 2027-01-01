using FluentResults;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI;

[Authorize]
public partial class FoodServiceEditor : ComponentBase
{
    private const string ListUrl = "menu/services";

    private IReadOnlyList<EligibleDishView> _activeDishes = [];
    private FieldErrors _errors = new();
    private FoodServiceInput? _input;
    private string? _savedName;
    private string? _loadMessage;
    private (FoodServiceComponentInput Component, int Index)? _removed;
    private ElementReference _addButton;
    private ElementReference _alertElement;
    private bool _focusAlert;
    private bool _hasChanges;
    private bool _isActive = true;
    private bool _isSaving;

    [Inject] private IDishCatalog DishCatalog { get; set; } = default!;
    [Inject] private IFoodServiceCatalog Catalog { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;
    [Inject] private IJSRuntime Js { get; set; } = default!;
    [Inject] private ILogger<FoodServiceEditor> Logger { get; set; } = default!;

    /// <summary>
    /// The service to edit, or null to create one.
    /// </summary>
    [Parameter] public Guid? Id { get; set; }

    private string Title => Id is null ? "Nuevo servicio" : _savedName ?? "Servicio";

    private string? RemovedMessage => _removed is not { } removed
        ? null
        : string.IsNullOrWhiteSpace(removed.Component.Name)
            ? "Se eliminó un componente"
            : $"Se eliminó {removed.Component.Name}";

    private string? NameError => _errors[nameof(SaveFoodServiceRequest.Name)];

    protected override async Task OnInitializedAsync()
    {
        try
        {
            var service = Id is { } id ? await Catalog.FindAsync(id) : null;
            if (Id is not null && service is null)
            {
                _loadMessage = "No se encontró el servicio";
                return;
            }

            _activeDishes =
            [
                .. (await DishCatalog.ListAsync()).Where(dish => dish.IsActive)
                    .Select(dish => new EligibleDishView(dish.Id, dish.Name, dish.IsActive))
            ];
            _savedName = service?.Name;
            _isActive = service?.IsActive ?? true;
            _input = service is null ? new FoodServiceInput() : FoodServiceInput.From(service);
            if (service is null)
            {
                _input.Components.Add(new FoodServiceComponentInput());
            }
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Unable to load the food service.");
            _loadMessage = "No se pudo cargar el servicio. Recarga la página.";
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_focusAlert)
        {
            _focusAlert = false;
            await _alertElement.FocusAsync();
        }
    }

    private async Task ConfirmLeavingAsync(LocationChangingContext context)
    {
        if (_hasChanges &&
            !await Js.InvokeAsync<bool>("confirm", "Hay cambios sin guardar. ¿Quieres salir y perderlos?"))
        {
            context.PreventNavigation();
        }
    }

    private void AddComponent()
    {
        _input!.Components.Add(new FoodServiceComponentInput());
        // A new, empty component should not start covered in messages.
        _errors = new FieldErrors();
        _removed = null;
        _hasChanges = true;
    }

    private void Move(FoodServiceComponentInput component, int offset)
    {
        _input!.Move(component, offset);
        HandleChanged();
    }

    private async Task RemoveAsync(FoodServiceComponentInput component)
    {
        var index = _input!.Components.IndexOf(component);
        _input.Components.RemoveAt(index);
        HandleChanged();
        _removed = (component, index);
        // The pressed button is gone. Keep keyboard users next to the undo option without moving the page.
        await _addButton.FocusAsync(preventScroll: true);
    }

    private void UndoRemove()
    {
        if (_removed is { } removed)
        {
            _input!.Components.Insert(Math.Min(removed.Index, _input.Components.Count), removed.Component);
            _removed = null;
            HandleChanged();
        }
    }

    /// <summary>
    /// After a rejected save, messages disappear as soon as their cause is corrected and follow components that move.
    /// </summary>
    private void HandleChanged()
    {
        _hasChanges = true;
        if (_errors.Any)
        {
            _errors = _input!.ToRequest().Errors;
        }
    }

    private async Task SaveAsync()
    {
        var (request, errors) = _input!.ToRequest();
        _errors = errors;
        if (!_errors.Any && await TryAsync(async () => Id is { } id
                ? await Catalog.UpdateAsync(id, request)
                : (await Catalog.CreateAsync(request)).ToResult()))
        {
            _hasChanges = false;
            Navigation.NavigateTo(ListUrl);
            return;
        }

        _focusAlert = _errors.Any;
    }

    private async Task ToggleActiveAsync()
    {
        _errors = new FieldErrors();
        if (await TryAsync(() => Catalog.SetActiveAsync(Id!.Value, !_isActive)))
        {
            _isActive = !_isActive;
        }
    }

    private async Task<bool> TryAsync(Func<Task<Result>> operation)
    {
        if (_isSaving)
        {
            return false;
        }

        _isSaving = true;
        try
        {
            _errors.Add(await operation());
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Unable to save the food service.");
            _errors.AddGeneral("No se pudo guardar el servicio. Inténtalo de nuevo.");
        }
        finally
        {
            _isSaving = false;
        }

        return !_errors.Any;
    }
}
