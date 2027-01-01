using FluentResults;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.Domain;

/// <summary>
/// Configuration rules that need no stored data.
/// </summary>
internal static class MenuRules
{
    internal const int MaxNameLength = 100;
    internal const decimal MaxPrice = 999_999.99m;

    internal static Result Validate(SaveDishRequest request)
    {
        var errors = new List<IError>();
        AddNameErrors(errors, request.Name, nameof(request.Name));

        if (request.Unit is null && request.UnitPrice is not null)
        {
            errors.Add(FieldError("Elige si el plato se vende por ración o por libra.", nameof(request.Unit)));
        }
        else if (request.Unit is not null && request.UnitPrice is null)
        {
            errors.Add(FieldError("Ingresa el precio del plato.", nameof(request.UnitPrice)));
        }

        if (request.Unit is { } unit && !Enum.IsDefined(unit))
        {
            errors.Add(FieldError("Elige si el plato se vende por ración o por libra.", nameof(request.Unit)));
        }

        if (request.UnitPrice is { } price)
        {
            AddPriceErrors(errors, price, nameof(request.UnitPrice));
        }

        return errors.Count == 0 ? Result.Ok() : Result.Fail(errors);
    }

    internal static Result Validate(SaveFoodServiceRequest request)
    {
        var errors = new List<IError>();
        AddNameErrors(errors, request.Name, nameof(request.Name));
        AddPriceErrors(errors, request.Price, nameof(request.Price));

        if (request.Components.Count == 0)
        {
            errors.Add(FieldError("Agrega al menos un componente.", nameof(request.Components)));
        }

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var index = 0; index < request.Components.Count; index++)
        {
            var component = request.Components[index];
            AddNameErrors(errors, component.Name, ComponentField(index, nameof(component.Name)));
            if (!string.IsNullOrWhiteSpace(component.Name) && !names.Add(component.Name.Trim()))
            {
                errors.Add(FieldError("Ya hay otro componente con este nombre.",
                    ComponentField(index, nameof(component.Name))));
            }

            if (component.MinSelections < 0)
            {
                errors.Add(FieldError("El mínimo no puede ser negativo.",
                    ComponentField(index, nameof(component.MinSelections))));
            }

            if (component.MaxSelections < 1)
            {
                errors.Add(FieldError("El máximo debe ser al menos 1.",
                    ComponentField(index, nameof(component.MaxSelections))));
            }
            else if (component.MaxSelections < component.MinSelections)
            {
                errors.Add(FieldError("El máximo no puede ser menor que el mínimo.",
                    ComponentField(index, nameof(component.MaxSelections))));
            }

            if (component.DishIds.Count == 0)
            {
                errors.Add(FieldError("Elige al menos un plato.", ComponentField(index, nameof(component.DishIds))));
            }
        }

        var componentIds = request.Components.Where(component => component.Id is not null)
            .Select(component => component.Id).ToList();
        if (componentIds.Distinct().Count() != componentIds.Count)
        {
            errors.Add(FieldError("Un componente está repetido.", nameof(request.Components)));
        }

        return errors.Count == 0 ? Result.Ok() : Result.Fail(errors);
    }

    /// <summary>
    /// Names the request field that caused the error so a form can show the message next to it.
    /// </summary>
    internal static Error FieldError(string message, string field) =>
        new Error(message).WithMetadata("Fields", new[] { field });

    internal static string ComponentField(int index, string field) => $"Components[{index}].{field}";

    private static void AddNameErrors(List<IError> errors, string? name, string field)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add(FieldError("Ingresa un nombre.", field));
        }
        else if (name.Trim().Length > MaxNameLength)
        {
            errors.Add(FieldError($"El nombre no puede pasar de {MaxNameLength} caracteres.", field));
        }
    }

    private static void AddPriceErrors(List<IError> errors, decimal price, string field)
    {
        if (price <= 0)
        {
            errors.Add(FieldError("El precio debe ser mayor que cero.", field));
        }
        else if (price > MaxPrice)
        {
            errors.Add(FieldError("El precio es demasiado alto.", field));
        }
        else if (decimal.Round(price, 2) != price)
        {
            errors.Add(FieldError("El precio admite hasta dos decimales.", field));
        }
    }
}
