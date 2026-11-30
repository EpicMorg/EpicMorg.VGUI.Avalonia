using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;

namespace EpicMorg.VGUI.Avalonia.Schemes;

/// <summary>
/// Converts a VGUI scheme <c>.res</c> file (TrackerScheme / SourceScheme / Steam skin)
/// into the resource keys used by the theme's control templates.
/// </summary>
/// <remarks>
/// Each key is looked up through a list of candidate names: the VGUI2 <c>BaseSettings</c>
/// entry first (e.g. <c>TextEntry.BgColor</c>), then old Steam-skin names, then the plain
/// <c>Colors</c> entry. Values may be <c>"R G B A"</c> literals or names of other colours or
/// settings, resolved recursively. Anything missing falls back to the GoldSrc values
/// (from the bundled <c>GoldSrc.res</c>, the reference scheme).
/// </remarks>
public static class ResSchemeLoader
{
    // Tahoma's line height (ascent + descent) is about 1.207 em; VGUI "tall" is that height in pixels.
    private const double TallToEm = 1.207;

    public static ResourceDictionary Load(string resText)
    {
        var root = KeyValues.Parse(resText);
        var scheme = root["Scheme"] ?? root;
        var colors = scheme["Colors"];
        var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (scheme["BaseSettings"] is { } baseSettings)
            Flatten(baseSettings, prefix: null, settings);

        Color? Resolve(string? value, int depth = 0)
        {
            if (value is null || depth > 10)
                return null;
            if (TryParseRgba(value, out var literal))
                return literal;
            if (colors?[value]?.Value is { } named)
                return Resolve(named, depth + 1);
            if (settings.TryGetValue(value, out var setting))
                return Resolve(setting, depth + 1);
            return null;
        }

        Color Pick(string fallback, params string[] candidates)
        {
            foreach (var name in candidates)
            {
                if (Resolve(name) is { } color)
                    return color;
            }
            return Color.Parse(fallback);
        }

        var dict = new ResourceDictionary();
        void Brush(string key, string fallback, params string[] candidates) =>
            dict[key] = new SolidColorBrush(Pick(fallback, candidates));

        Brush("VguiBackground", "#4C5844", "Frame.BgColor", "Panel.BgColor", "BgColor", "ControlBG");
        Brush("VguiBackgroundDark", "#3E4637", "TextEntry.BgColor", "ListPanel.BgColor", "WindowBgColor", "ListBG", "WindowBG");
        Brush("VguiBorderBright", "#889180", "Border.Bright", "BorderBright");
        Brush("VguiBorderDark", "#282E22", "Border.Dark", "BorderDark");
        Brush("VguiFocusBorder", "#000000", "Border.Selection", "BorderSelection");
        Brush("VguiScrollTrack", "#5A6A50", "ScrollBarButton.BgColor", "ScrollBarSlider.ScrollBarSliderBgColor", "ControlDarkBG");
        Brush("VguiTitleText", "#FFFFFF", "FrameTitleBar.TextColor", "TitleBarFgColor", "TitleText");
        Brush("VguiTitleTextInactive", "#889180", "TitleBarDisabledFgColor", "TitleDimText");

        Brush("VguiText", "#D8DED3", "Label.TextColor", "Panel.FgColor", "FgColor", "ControlText");
        Brush("VguiTextBright", "#FFFFFF", "Label.TextBrightColor", "BrightBaseText");
        Brush("VguiTextDim", "#A0AA95", "Label.TextDullColor", "DimBaseText");
        Brush("VguiTextDisabled", "#75806F", "Label.DisabledFgColor1", "DisabledFgColor1", "DisabledText1");

        Brush("VguiSelection", "#958831", "ListPanel.SelectedBgColor", "SelectionBgColor", "SelectionBG");
        Brush("VguiSelectionText", "#FFFFFF", "ListPanel.SelectedTextColor", "SelectionFgColor", "SelectedText");
        Brush("VguiAccent", "#C4B550", "Label.SelectedTextColor", "CheckButton.SelectedTextColor", "BrightControlText");
        Brush("VguiArrow", "#A0AA95", "ComboBoxButton.ArrowColor", "MenuButton.ButtonArrowColor", "DimBaseText");
        Brush("VguiArrowArmed", "#FFFFFF", "ComboBoxButton.ArmedArrowColor", "MenuButton.ArmedArrowColor", "BrightBaseText");
        // Check box / radio: inset box with its own border colours, background and check colour.
        Brush("VguiCheckBackground", "#3E4637", "CheckButton.BgColor", "CheckBgColor", "ListBG");
        Brush("VguiCheckBorderDark", "#282E22", "CheckButton.Border1", "CheckButtonBorder1", "Border.Dark", "BorderDark");
        Brush("VguiCheckBorderBright", "#889180", "CheckButton.Border2", "CheckButtonBorder2", "Border.Bright", "BorderBright");
        Brush("VguiCheckMark", "#C4B550", "CheckButton.Check", "CheckButtonCheck", "BrightControlText");

        // Disabled text: DisabledFgColor1 with a 1px DisabledFgColor2 shadow ("inset" look).
        dict["VguiDisabledEmboss"] = new DropShadowEffect
        {
            OffsetX = 1,
            OffsetY = 1,
            BlurRadius = 0,
            Opacity = 1,
            Color = Pick("#282E22", "Label.DisabledFgColor2", "DisabledFgColor2", "DisabledText2"),
        };

        // List / tree selection while the list does not have keyboard focus.
        Brush("VguiSelectionInactive", "#282E22", "ListPanel.SelectedOutOfFocusBgColor", "SelectionBG2");

        // Menus (Menu.* in VGUI2, nested Menu { } in old Steam skins: both flatten to Menu.*).
        Brush("VguiMenuText", "#A0AA95", "Menu.FgColor", "DimBaseText");
        Brush("VguiMenuBackground", "#4C5844", "Menu.BgColor", "ControlBG");
        Brush("VguiMenuArmedText", "#FFFFFF", "Menu.ArmedFgColor", "BrightBaseText");
        Brush("VguiMenuArmedBackground", "#958831", "Menu.ArmedBgColor", "SelectionBG");
        Brush("VguiMenuDivider", "#282E22", "Menu.DividerColor", "BorderDark");

        // Property sheet (tab control).
        Brush("VguiTabText", "#D8DED3", "PropertySheet.TextColor", "ControlText");
        Brush("VguiTabSelectedText", "#C4B550", "PropertySheet.SelectedTextColor", "BrightControlText");

        // Slider.
        Brush("VguiSliderTrack", "#1F1F1F", "SliderTrackColor", "Slider.TrackColor");
        Brush("VguiSliderNob", "#5A6A50", "Slider.NobColor", "Slider.SliderBgColor", "ControlDarkBG");
        Brush("VguiSliderTick", "#7F8C7F", "SliderTickColor");

        // Links and tooltips.
        Brush("VguiLink", "#C4B550", "URLLabel.TextColor", "URLTextColor", "BrightControlText");
        Brush("VguiTooltipText", "#D8DED3", "Tooltip.TextColor", "BaseText");
        Brush("VguiTooltipBackground", "#4C5844", "Tooltip.BgColor", "ControlBG");

        dict["VguiScrollBarThickness"] =
            double.TryParse(settings.GetValueOrDefault("ScrollBar.Wide"), NumberStyles.Float, CultureInfo.InvariantCulture, out var wide)
                ? wide
                : 17d;

        var fonts = scheme["Fonts"];
        var (family, size) = ReadFont(fonts?["Default"], "Tahoma", 16);
        var (_, smallSize) = ReadFont(fonts?["DefaultSmall"], family, 13);
        dict["VguiFontFamily"] = new FontFamily($"{family}, Tahoma, Verdana, DejaVu Sans");
        dict["VguiFontSize"] = size;
        dict["VguiFontSizeSmall"] = smallSize;

        return dict;
    }

    private static (string Family, double Size) ReadFont(KeyValues? font, string fallbackName, double fallbackTall)
    {
        // A font entry lists alternatives "1", "2", ...; the first one is the primary face.
        var first = font?.Children.FirstOrDefault(c => c.Value is null);
        var name = first?["name"]?.Value ?? fallbackName;
        var tall = double.TryParse(first?["tall"]?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var t)
            ? t
            : fallbackTall;
        return (name, Math.Round(tall / TallToEm));
    }

    /// <summary>Flattens nested old-format sections (<c>Menu { FgColor }</c>) to <c>Menu.FgColor</c>.</summary>
    private static void Flatten(KeyValues node, string? prefix, Dictionary<string, string> into)
    {
        foreach (var child in node.Children)
        {
            var key = prefix is null ? child.Key : $"{prefix}.{child.Key}";
            if (child.Value is { } value)
                into.TryAdd(key, value);
            else
                Flatten(child, key, into);
        }
    }

    private static bool TryParseRgba(string value, out Color color)
    {
        color = default;
        var parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length is not (3 or 4))
            return false;

        var channels = new byte[4] { 0, 0, 0, 255 };
        for (var i = 0; i < parts.Length; i++)
        {
            if (!byte.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out channels[i]))
                return false;
        }

        color = Color.FromArgb(channels[3], channels[0], channels[1], channels[2]);
        return true;
    }
}
