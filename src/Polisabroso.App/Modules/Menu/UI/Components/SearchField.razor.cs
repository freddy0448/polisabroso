using Microsoft.AspNetCore.Components;

namespace Polisabroso.Modules.Menu.UI.Components;

public partial class SearchField : ComponentBase
{
    private ElementReference _input;

    /// <summary>
    /// The typed text. When a component stands between this field and the page, the field redraws before the new
    /// <see cref="Value"/> reaches it, and showing the old one would erase letters on a slow connection.
    /// </summary>
    private string _value = string.Empty;

    [Parameter, EditorRequired] public string Id { get; set; } = string.Empty;
    [Parameter, EditorRequired] public string Label { get; set; } = string.Empty;

    /// <summary>
    /// Shown inside the field when the label says more than fits. Defaults to the label.
    /// </summary>
    [Parameter] public string? Placeholder { get; set; }

    [Parameter] public string Value { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> ValueChanged { get; set; }

    public ValueTask FocusAsync() => _input.FocusAsync();

    protected override void OnParametersSet() => _value = Value;

    private Task SetValueAsync(string value)
    {
        _value = value;
        return ValueChanged.InvokeAsync(value);
    }
}
