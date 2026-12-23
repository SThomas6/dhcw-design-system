using DHCW.DesignSystem.Core.Fields;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace DHCW.DesignSystem.Maui;

/// <summary>
/// The DHCW design system text input as a native MAUI control, drawn from a core <see cref="TextField"/>.
/// <para>
/// The field holds the label, hint, value, state and validation. This control only decides how that looks
/// and how it's announced, and it never validates by itself.
/// </para>
/// <para>
/// A core field doesn't say when it changes. After you change one in code, including by calling
/// <see cref="FieldBase{TValue}.Validate"/>, call <see cref="Refresh"/> to show the result.
/// </para>
/// </summary>
public class NhswTextInput : ContentView
{
    // These are written straight into the design system's _input-base.scss and _focus-ring.scss, not tokens.
    private const double MinimumHeight = 40;
    private const double BorderWidth = 2;
    private const double FocusedBorderWidth = 4;
    private const double FocusRingWidth = 3;

    public static readonly BindableProperty FieldProperty = BindableProperty.Create(
        nameof(Field), typeof(TextField), typeof(NhswTextInput),
        propertyChanged: (control, _, _) => ((NhswTextInput)control).Refresh());

    public static readonly BindableProperty KeyboardProperty = BindableProperty.Create(
        nameof(Keyboard), typeof(Keyboard), typeof(NhswTextInput), Keyboard.Default,
        propertyChanged: (control, _, keyboard) => ((NhswTextInput)control).Input.Keyboard = (Keyboard)keyboard);

    public static readonly BindableProperty ErrorPrefixProperty = BindableProperty.Create(
        nameof(ErrorPrefix), typeof(string), typeof(NhswTextInput), "Error",
        propertyChanged: (control, _, _) => ((NhswTextInput)control).Refresh());

    public NhswTextInput()
    {
        Input.TextChanged += OnTextChanged;
        Input.Focused += (_, _) => DrawBorder();
        Input.Unfocused += (_, _) => DrawBorder();

        Box.Content = Input;
        FocusRing.Content = Box;

        var group = new Grid
        {
            ColumnDefinitions = [new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)],
        };
        group.Add(ErrorBar, column: 0);
        group.Add(Parts, column: 1);
        Parts.Add(LabelText);
        Parts.Add(HintText);
        Parts.Add(ErrorText);
        Parts.Add(FocusRing);

        Margin = new Thickness(0, 0, 0, NhswTokens.FormGroupMarginMobile);
        Content = group;
        Refresh();
    }

    /// <summary>Raised after the user changes the text. <see cref="FieldBase{TValue}.Value"/> is already up to date.</summary>
    public event EventHandler? ValueChanged;

    /// <summary>The core field to draw. Nothing is shown until it's set.</summary>
    public TextField? Field
    {
        get => (TextField?)GetValue(FieldProperty);
        set => SetValue(FieldProperty, value);
    }

    /// <summary>Which on-screen keyboard to show, for example <see cref="Keyboard.Email"/>.</summary>
    public Keyboard Keyboard
    {
        get => (Keyboard)GetValue(KeyboardProperty);
        set => SetValue(KeyboardProperty, value);
    }

    /// <summary>
    /// Read out before the error message by screen readers. Defaults to "Error"; set it to the Welsh word
    /// on Welsh pages.
    /// </summary>
    public string ErrorPrefix
    {
        get => (string)GetValue(ErrorPrefixProperty);
        set => SetValue(ErrorPrefixProperty, value);
    }

    // The parts of the control, internal so the tests can check them.
    internal Entry Input { get; } = new()
    {
        BackgroundColor = Colors.Transparent,
        FontSize = NhswTokens.FontSizeBody,
    };

    internal Label LabelText { get; } = new()
    {
        TextColor = NhswTokens.PrimaryTextColour,
        FontSize = NhswTokens.FontSizeBodyMobile,
        Margin = new Thickness(0, 0, 0, NhswTokens.Space4),
    };

    internal Label HintText { get; } = new()
    {
        TextColor = NhswTokens.SecondaryTextColour,
        FontSize = NhswTokens.FontSizeBodyMobile,
        Margin = new Thickness(0, 0, 0, NhswTokens.HintMarginBottom),
    };

    internal Label ErrorText { get; } = new()
    {
        TextColor = NhswTokens.InputInvalid,
        FontSize = NhswTokens.FontSizeBodyMobile,
        FontAttributes = FontAttributes.Bold,
        Margin = new Thickness(0, 0, 0, NhswTokens.ErrorMarginBottom),
    };

    /// <summary>The red line down the left of a field with an error.</summary>
    internal BoxView ErrorBar { get; } = new()
    {
        Color = NhswTokens.InputInvalid,
        WidthRequest = NhswTokens.FormGroupErrorBorder,
    };

    internal Border Box { get; } = new() { MinimumHeightRequest = MinimumHeight };

    /// <summary>
    /// The yellow ring around a focused input. Its space is always there, and the negative margin cancels it
    /// out, so nothing moves when the input gets focus.
    /// </summary>
    internal Border FocusRing { get; } = new()
    {
        StrokeThickness = FocusRingWidth,
        Margin = -FocusRingWidth,
    };

    private VerticalStackLayout Parts { get; } = [];

    private bool HasError => Field is { IsValid: false };

    /// <summary>
    /// Draws the field again. Call it after changing the field in code: its value, error, or whether it's
    /// disabled or read-only. Typing doesn't need it.
    /// </summary>
    public void Refresh()
    {
        Content.IsVisible = Field is not null;
        if (Field is null)
        {
            return;
        }

        LabelText.Text = Field.Label;
        LabelText.FontAttributes = HasError ? FontAttributes.None : FontAttributes.Bold;

        HintText.Text = Field.Hint;
        HintText.IsVisible = !string.IsNullOrWhiteSpace(Field.Hint);

        var spokenError = string.IsNullOrWhiteSpace(ErrorPrefix)
            ? Field.ErrorMessage
            : $"{ErrorPrefix}: {Field.ErrorMessage}";
        ErrorText.Text = Field.ErrorMessage;
        ErrorText.IsVisible = HasError;
        SemanticProperties.SetDescription(ErrorText, spokenError);

        ErrorBar.IsVisible = HasError;
        Parts.Padding = new Thickness(HasError ? NhswTokens.FormGroupErrorPadding : 0, 0, 0, 0);

        Input.Text = Field.Value;
        Input.IsEnabled = !Field.IsDisabled;
        Input.IsReadOnly = Field.IsReadOnly;
        Input.TextColor = Field.IsDisabled ? NhswTokens.InputDisabledText : NhswTokens.InputText;
        FieldSemantics.Apply(
            Input, Field.Label, Field.Hint, HasError ? spokenError : null, OperatingSystem.IsAndroid());

        Box.BackgroundColor = Field.IsDisabled ? NhswTokens.InputDisabledBackground : NhswTokens.InputBackground;
        DrawBorder();
    }

    private void DrawBorder()
    {
        var focused = Input.IsFocused;
        var width = focused ? FocusedBorderWidth : BorderWidth;

        Box.Stroke = focused ? NhswTokens.InputBorderFocused
            : HasError ? NhswTokens.InputInvalid
            : NhswTokens.InputBorder;
        Box.StrokeThickness = width;

        // The thicker border takes its extra width from the padding, so the text doesn't move.
        Box.Padding = NhswTokens.Space8 + BorderWidth - width;

        FocusRing.Stroke = focused ? NhswTokens.InputFocus : Colors.Transparent;
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        // Showing the field's own value also raises TextChanged. An empty input can be null or "".
        if (Field is null || (e.NewTextValue ?? "") == (Field.Value ?? ""))
        {
            return;
        }

        if (Field.IsDisabled || Field.IsReadOnly)
        {
            Input.Text = Field.Value;
            return;
        }

        Field.Value = e.NewTextValue;
        ValueChanged?.Invoke(this, EventArgs.Empty);
    }
}
