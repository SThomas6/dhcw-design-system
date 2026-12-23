using Microsoft.Maui.Controls;

namespace DHCW.DesignSystem.Maui;

/// <summary>
/// What a screen reader says for a field's input. MAUI has no equivalent of aria-describedby, so the hint
/// and the error have to be given to the input as text.
/// </summary>
internal static class FieldSemantics
{
    /// <summary>
    /// Sets what's read out. The error includes its prefix, such as "Error: Enter your full name".
    /// Microsoft warns that a Description on an Entry stops TalkBack's actions working on Android, so there
    /// the label goes in the Hint with everything else.
    /// </summary>
    public static void Apply(Entry input, string label, string? hint, string? error, bool isAndroid)
    {
        if (isAndroid)
        {
            input.ClearValue(SemanticProperties.DescriptionProperty);
            SetHint(input, Sentences(label, hint, error));
        }
        else
        {
            SemanticProperties.SetDescription(input, label);
            SetHint(input, Sentences(hint, error));
        }
    }

    private static void SetHint(Entry input, string text)
    {
        if (text.Length == 0)
        {
            input.ClearValue(SemanticProperties.HintProperty);
        }
        else
        {
            SemanticProperties.SetHint(input, text);
        }
    }

    /// <summary>Ends each part like a sentence, so the screen reader pauses between them.</summary>
    private static string Sentences(params string?[] parts) =>
        string.Join(' ', parts
            .Where(part => !string.IsNullOrWhiteSpace(part))
            .Select(part => part!.Trim())
            .Select(part => part[^1] is '.' or '?' or '!' ? part : part + "."));
}
