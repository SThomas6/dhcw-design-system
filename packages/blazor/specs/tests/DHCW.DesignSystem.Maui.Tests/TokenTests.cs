using System.Globalization;
using System.Text.RegularExpressions;
using DHCW.DesignSystem.Core.Fields;
using Microsoft.Maui.Graphics;

namespace DHCW.DesignSystem.Maui.Tests;

public class TokenTests
{
    private static readonly Dictionary<string, string> DesignSystem = ReadTokens();

    public static TheoryData<string, Color> Colours => new()
    {
        { "nhswales-primary-text-colour", NhswTokens.PrimaryTextColour },
        { "nhswales-secondary-text-colour", NhswTokens.SecondaryTextColour },
        { "nhsw-colour-input-text", NhswTokens.InputText },
        { "nhsw-colour-input-background", NhswTokens.InputBackground },
        { "nhsw-colour-input-border", NhswTokens.InputBorder },
        { "nhswales-primary-border-colour", NhswTokens.InputBorderFocused },
        { "nhsw-colour-input-focus", NhswTokens.InputFocus },
        { "nhsw-colour-input-invalid", NhswTokens.InputInvalid },
        { "nhsw-colour-input-disabled-background", NhswTokens.InputDisabledBackground },
        { "nhsw-colour-input-disabled-text", NhswTokens.InputDisabledText },
    };

    public static TheoryData<string, double> Sizes => new()
    {
        { "nhsw-font-size-body", NhswTokens.FontSizeBody },
        { "nhsw-font-size-body-mobile", NhswTokens.FontSizeBodyMobile },
        { "nhsw-space-4", NhswTokens.Space4 },
        { "nhsw-space-8", NhswTokens.Space8 },
        { "nhsw-hint-margin-bottom", NhswTokens.HintMarginBottom },
        { "nhsw-error-margin-bottom", NhswTokens.ErrorMarginBottom },
        { "nhsw-form-group-margin-mobile", NhswTokens.FormGroupMarginMobile },
        { "nhsw-form-group-error-border", NhswTokens.FormGroupErrorBorder },
        { "nhsw-form-group-error-padding", NhswTokens.FormGroupErrorPadding },
    };

    [Theory]
    [MemberData(nameof(Colours))]
    public void Colours_match_the_design_system(string token, Color colour)
    {
        Assert.Equal(Color.FromArgb(Resolve(token)), colour);
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Sizes_match_the_design_system(string token, double size)
    {
        var value = Resolve(token);
        var number = double.Parse(value.TrimEnd('p', 'x', 'r', 'e', 'm'), CultureInfo.InvariantCulture);

        Assert.Equal(value.EndsWith("rem", StringComparison.Ordinal) ? number * 16 : number, size);
    }

    [Fact]
    public void Core_does_not_depend_on_MAUI()
    {
        var references = typeof(FieldBase<>).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(references, name => name.Name!.StartsWith("Microsoft.Maui", StringComparison.Ordinal));
    }

    /// <summary>Follows one token to another, such as var(--nhswales-focus-colour).</summary>
    private static string Resolve(string token)
    {
        var value = DesignSystem[token];
        var other = Regex.Match(value, @"^var\(--(.+)\)$");
        return other.Success ? Resolve(other.Groups[1].Value) : value;
    }

    private static Dictionary<string, string> ReadTokens()
    {
        const string Path = "packages/web/src/tokens/_custom-properties.scss";
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(System.IO.Path.Combine(folder.FullName, Path)))
        {
            folder = folder.Parent;
        }

        Assert.NotNull(folder);
        return Regex.Matches(File.ReadAllText(System.IO.Path.Combine(folder.FullName, Path)), @"--([\w-]+):\s*([^;]+);")
            .ToDictionary(match => match.Groups[1].Value, match => match.Groups[2].Value);
    }
}
