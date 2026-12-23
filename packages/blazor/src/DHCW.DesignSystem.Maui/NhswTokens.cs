using Microsoft.Maui.Graphics;

namespace DHCW.DesignSystem.Maui;

/// <summary>
/// The design system's tokens that the controls use, copied from packages/web/src/tokens/_custom-properties.scss
/// because MAUI can't read CSS. A test fails if a value here stops matching that file.
/// Sizes are in MAUI's device-independent units: 1px is 1 unit and 1rem is 16.
/// </summary>
internal static class NhswTokens
{
    public static readonly Color PrimaryTextColour = Color.FromArgb("#212b32");
    public static readonly Color SecondaryTextColour = Color.FromArgb("#4c6272");

    public static readonly Color InputText = PrimaryTextColour;
    public static readonly Color InputBackground = Color.FromArgb("#ffffff");
    public static readonly Color InputBorder = Color.FromArgb("#4c6272");
    public static readonly Color InputBorderFocused = Color.FromArgb("#212b32");
    public static readonly Color InputFocus = Color.FromArgb("#ffeb3b");
    public static readonly Color InputInvalid = Color.FromArgb("#d5281b");
    public static readonly Color InputDisabledBackground = Color.FromArgb("#dbe0e3");
    public static readonly Color InputDisabledText = PrimaryTextColour;

    public const double FontSizeBody = 19;
    public const double FontSizeBodyMobile = 16;

    public const double Space4 = 4;
    public const double Space8 = 8;

    public const double HintMarginBottom = 16;
    public const double ErrorMarginBottom = 8;
    public const double FormGroupMarginMobile = 16;
    public const double FormGroupErrorBorder = 4;
    public const double FormGroupErrorPadding = 16;
}
