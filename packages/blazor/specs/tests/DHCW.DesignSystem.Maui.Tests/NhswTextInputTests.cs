using DHCW.DesignSystem.Core.Fields;
using DHCW.DesignSystem.Core.Validation.Rules;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Graphics;

namespace DHCW.DesignSystem.Maui.Tests;

/// <summary>
/// Creates the real control and checks its parts. There's no device or app here, so these can't show how it
/// looks or what a screen reader actually says.
/// </summary>
public class NhswTextInputTests
{
    private const string Required = "Enter your full name";

    private static TextField FullName(string? hint = null)
    {
        var field = new TextField("full-name", "Full name") { Hint = hint };
        field.Require(Required);
        return field;
    }

    private static NhswTextInput Draw(TextField field) => new() { Field = field };

    private static NhswTextInput DrawWithError(TextField field)
    {
        field.Validate();
        return Draw(field);
    }

    private static Color? Colour(Brush? brush) => (brush as SolidColorBrush)?.Color;

    // The label and hint

    [Fact]
    public void Shows_the_label_and_hint()
    {
        var control = Draw(FullName(hint: "As shown on your passport"));

        Assert.Equal("Full name", control.LabelText.Text);
        Assert.Equal("As shown on your passport", control.HintText.Text);
        Assert.True(control.HintText.IsVisible);
    }

    [Fact]
    public void Leaves_no_gap_for_a_missing_hint()
    {
        Assert.False(Draw(FullName()).HintText.IsVisible);
    }

    [Fact]
    public void Shows_nothing_until_it_has_a_field()
    {
        var control = new NhswTextInput();
        Assert.False(control.Content.IsVisible);

        control.Field = FullName();
        Assert.True(control.Content.IsVisible);

        control.Field = null;
        Assert.False(control.Content.IsVisible);
    }

    // The value

    [Fact]
    public void Shows_the_fields_starting_value()
    {
        var field = FullName();
        field.Value = "Test Person";

        Assert.Equal("Test Person", Draw(field).Input.Text);
    }

    [Fact]
    public void Typing_updates_the_field()
    {
        var field = FullName();
        var control = Draw(field);

        control.Input.Text = "Test";

        Assert.Equal("Test", field.Value);
    }

    [Fact]
    public void The_field_is_up_to_date_when_ValueChanged_is_raised()
    {
        var field = FullName();
        var control = Draw(field);
        var seen = new List<string?>();
        control.ValueChanged += (_, _) => seen.Add(field.Value);

        control.Input.Text = "T";
        control.Input.Text = "Te";
        control.Input.Text = "";

        Assert.Equal(["T", "Te", ""], seen);
    }

    [Fact]
    public void Refresh_shows_a_value_set_in_code()
    {
        var field = FullName();
        var control = Draw(field);
        field.Value = "Set in code";

        control.Refresh();

        Assert.Equal("Set in code", control.Input.Text);
    }

    [Theory]
    [InlineData("Set in code")]
    [InlineData(null)]
    [InlineData("")]
    public void ValueChanged_is_only_for_the_users_changes(string? value)
    {
        var field = FullName();
        field.Value = "Before";
        var control = Draw(field);
        var raised = false;
        control.ValueChanged += (_, _) => raised = true;

        field.Value = value;
        control.Refresh();

        Assert.False(raised);
        Assert.Equal(value, field.Value);
    }

    [Fact]
    public void Typing_after_a_change_of_field_leaves_the_old_field_alone()
    {
        var first = FullName();
        first.Value = "First";
        var second = new TextField("town", "Town") { Value = "Second" };
        var control = Draw(first);

        control.Field = second;
        control.Input.Text = "Changed";

        Assert.Equal("Town", control.LabelText.Text);
        Assert.Equal("First", first.Value);
        Assert.Equal("Changed", second.Value);
    }

    // Validation

    [Fact]
    public void Starts_with_no_error()
    {
        var control = Draw(FullName());

        Assert.False(control.ErrorText.IsVisible);
        Assert.False(control.ErrorBar.IsVisible);
        Assert.Equal(NhswTokens.InputBorder, Colour(control.Box.Stroke));
        Assert.Equal(FontAttributes.Bold, control.LabelText.FontAttributes);
    }

    [Fact]
    public void Typing_never_validates()
    {
        var field = FullName();
        field.AddRule(new MaxLengthRule(3));
        var control = Draw(field);

        control.Input.Text = "Too long";

        Assert.True(field.IsValid);
        Assert.False(control.ErrorText.IsVisible);
    }

    [Fact]
    public void Shows_an_empty_required_fields_message()
    {
        var control = DrawWithError(FullName());

        Assert.Equal(Required, control.ErrorText.Text);
        Assert.True(control.ErrorText.IsVisible);
        Assert.True(control.ErrorBar.IsVisible);
        Assert.Equal(NhswTokens.InputInvalid, Colour(control.Box.Stroke));
        Assert.Equal(FontAttributes.None, control.LabelText.FontAttributes);
    }

    [Fact]
    public void Shows_a_rules_message()
    {
        var field = FullName();
        field.AddRule(new MaxLengthRule(3));
        var control = Draw(field);

        control.Input.Text = "Too long";
        field.Validate();
        control.Refresh();

        Assert.Equal("Full name must be 3 characters or less", control.ErrorText.Text);
    }

    [Fact]
    public void Removes_the_error_once_the_answer_is_valid()
    {
        var field = FullName();
        var control = DrawWithError(field);

        control.Input.Text = "Test Person";
        Assert.True(field.Validate());
        control.Refresh();

        Assert.False(control.ErrorText.IsVisible);
        Assert.False(control.ErrorBar.IsVisible);
        Assert.Equal(NhswTokens.InputBorder, Colour(control.Box.Stroke));
        Assert.Null(SemanticProperties.GetHint(control.Input));
    }

    // Disabled and read-only

    [Fact]
    public void A_disabled_field_cant_be_changed_and_is_never_validated()
    {
        var field = FullName();
        field.Value = "Before";
        field.IsDisabled = true;
        var control = Draw(field);

        control.Input.Text = "After";

        Assert.False(control.Input.IsEnabled);
        Assert.Equal(NhswTokens.InputDisabledBackground, control.Box.BackgroundColor);
        Assert.Equal("Before", field.Value);
        Assert.Equal("Before", control.Input.Text);

        field.Value = null;
        Assert.True(field.Validate());
    }

    [Fact]
    public void A_read_only_field_cant_be_changed_but_is_still_validated()
    {
        var field = FullName();
        field.Value = "Before";
        field.IsReadOnly = true;
        var control = Draw(field);

        control.Input.Text = "After";

        Assert.True(control.Input.IsReadOnly);
        Assert.True(control.Input.IsEnabled);
        Assert.Equal("Before", field.Value);
        Assert.Equal("Before", control.Input.Text);

        field.Value = null;
        Assert.False(field.Validate());
    }

    [Fact]
    public void Can_be_enabled_again()
    {
        var field = FullName();
        field.IsDisabled = true;
        var control = Draw(field);

        field.IsDisabled = false;
        control.Refresh();

        Assert.True(control.Input.IsEnabled);
        Assert.Equal(NhswTokens.InputBackground, control.Box.BackgroundColor);
    }

    // Focus

    [Fact]
    public void Shows_a_yellow_ring_and_thicker_border_only_while_focused()
    {
        var control = DrawWithError(FullName());
        var textStartsAt = control.Box.StrokeThickness + control.Box.Padding.Left;

        ((IView)control.Input).IsFocused = true;

        Assert.Equal(NhswTokens.InputFocus, Colour(control.FocusRing.Stroke));
        Assert.Equal(NhswTokens.InputBorderFocused, Colour(control.Box.Stroke));
        Assert.Equal(4, control.Box.StrokeThickness);
        Assert.Equal(textStartsAt, control.Box.StrokeThickness + control.Box.Padding.Left);

        ((IView)control.Input).IsFocused = false;

        Assert.Equal(Colors.Transparent, Colour(control.FocusRing.Stroke));
        Assert.Equal(NhswTokens.InputInvalid, Colour(control.Box.Stroke));
        Assert.Equal(2, control.Box.StrokeThickness);
    }

    // What screen readers are given

    [Fact]
    public void The_input_is_named_by_its_label_and_described_by_its_hint_and_error()
    {
        var control = DrawWithError(FullName(hint: "As shown on your passport"));

        Assert.Equal("Full name", SemanticProperties.GetDescription(control.Input));
        Assert.Equal(
            "As shown on your passport. Error: Enter your full name.",
            SemanticProperties.GetHint(control.Input));
        Assert.Equal("Error: Enter your full name", SemanticProperties.GetDescription(control.ErrorText));
    }

    [Fact]
    public void The_error_prefix_can_be_changed_for_welsh()
    {
        var control = DrawWithError(FullName());

        control.ErrorPrefix = "Prefix";

        Assert.Equal("Prefix: Enter your full name.", SemanticProperties.GetHint(control.Input));
        Assert.Equal("Prefix: Enter your full name", SemanticProperties.GetDescription(control.ErrorText));
    }

    [Fact]
    public void On_Android_everything_goes_in_the_hint()
    {
        var input = new Entry();

        FieldSemantics.Apply(input, "What is your name?", "On your passport.", "Error: Enter it", isAndroid: true);

        Assert.Null(SemanticProperties.GetDescription(input));
        Assert.Equal("What is your name? On your passport. Error: Enter it.", SemanticProperties.GetHint(input));
    }

    // Using it in an app

    [Fact]
    public void Works_in_XAML_with_a_bound_field()
    {
        var page = new ContentPage().LoadFromXaml("""
            <ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                         xmlns:nhsw="clr-namespace:DHCW.DesignSystem.Maui;assembly=DHCW.DesignSystem.Maui">
                <nhsw:NhswTextInput Field="{Binding Email}" Keyboard="Email" />
            </ContentPage>
            """);

        page.BindingContext = new { Email = new TextField("email", "Email address") };

        var control = Assert.IsType<NhswTextInput>(page.Content);
        Assert.Equal("Email address", control.LabelText.Text);
        Assert.Same(Keyboard.Email, control.Input.Keyboard);
    }
}
