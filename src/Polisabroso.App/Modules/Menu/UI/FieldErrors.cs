using FluentResults;

namespace Polisabroso.Modules.Menu.UI;

/// <summary>
/// Messages for a form, keyed by the request field that caused them. The first message for a field wins.
/// </summary>
public sealed class FieldErrors
{
    private readonly Dictionary<string, string> _messages = [];

    /// <summary>
    /// The message that does not belong to one field, or a pointer to the marked fields.
    /// </summary>
    public string? Summary { get; private set; }

    public bool Any => Summary is not null;

    public string? this[string field] => _messages.GetValueOrDefault(field);

    public void Add(string field, string message)
    {
        _messages.TryAdd(field, message);
        Summary ??= "Revisa los campos marcados.";
    }

    public void Add(IResultBase result)
    {
        foreach (var error in result.Errors)
        {
            if (error.Metadata.TryGetValue("Fields", out var fields) && fields is string[] names)
            {
                foreach (var name in names)
                {
                    Add(name, error.Message);
                }
            }
            else
            {
                Summary = error.Message;
            }
        }
    }

    public void AddGeneral(string message) => Summary = message;
}
