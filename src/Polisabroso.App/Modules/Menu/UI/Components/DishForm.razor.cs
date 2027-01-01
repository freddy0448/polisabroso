using FluentResults;
using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI.Components;

public partial class DishForm : ComponentBase
{
    private static readonly (SaleUnit? Unit, string Label, string Hint)[] UnitOptions =
    [
        (SaleUnit.Pound, "Por libra", "Se pesa al vender, como 1.35 lb"),
        (SaleUnit.Ration, "Por ración", "Cantidades enteras"),
        (null, "No se vende suelto", "Solo dentro de un servicio")
    ];

    private DishInput _input = new();
    private FieldErrors _errors = new();
    private ElementReference _nameElement;
    private bool _isSaving;

    [Inject] private IDishCatalog Catalog { get; set; } = default!;
    [Inject] private ILogger<DishForm> Logger { get; set; } = default!;

    /// <summary>
    /// The dish to edit, or null to create one. Set <c>@key</c> so changing it starts a new form.
    /// </summary>
    [Parameter] public DishView? Dish { get; set; }

    /// <summary>
    /// Receives a message that describes what was saved.
    /// </summary>
    [Parameter] public EventCallback<string> OnSaved { get; set; }

    /// <summary>
    /// Receives the dish with its new state after it is activated or deactivated.
    /// </summary>
    [Parameter] public EventCallback<DishView> OnActiveChanged { get; set; }

    [Parameter] public EventCallback OnClose { get; set; }

    private string? NameError => _errors[nameof(SaveDishRequest.Name)];

    protected override void OnInitialized() => _input = DishInput.From(Dish);

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await _nameElement.FocusAsync();
        }
    }

    private void SelectUnit(SaleUnit? unit)
    {
        _input.Unit = unit;
        Revalidate();
    }

    /// <summary>
    /// After a rejected save, messages disappear as soon as their cause is corrected.
    /// </summary>
    private void Revalidate()
    {
        if (_errors.Any)
        {
            _errors = _input.ToRequest().Errors;
        }
    }

    private async Task SaveAsync()
    {
        var (request, errors) = _input.ToRequest();
        _errors = errors;
        if (!_errors.Any && await TryAsync(async () => Dish is null
                ? (await Catalog.CreateAsync(request)).ToResult()
                : await Catalog.UpdateAsync(Dish.Id, request)))
        {
            await OnSaved.InvokeAsync($"Se guardó {request.Name.Trim()}");
        }
    }

    private async Task ToggleActiveAsync()
    {
        _errors = new FieldErrors();
        var changed = Dish! with { IsActive = !Dish.IsActive };
        if (await TryAsync(() => Catalog.SetActiveAsync(changed.Id, changed.IsActive)))
        {
            await OnActiveChanged.InvokeAsync(changed);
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
            Logger.LogError(exception, "Unable to save the dish.");
            _errors.AddGeneral("No se pudo guardar el plato. Inténtalo de nuevo.");
        }
        finally
        {
            _isSaving = false;
        }

        return !_errors.Any;
    }
}
