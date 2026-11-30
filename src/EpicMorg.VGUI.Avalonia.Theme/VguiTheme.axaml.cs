using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using EpicMorg.VGUI.Avalonia.Schemes;

namespace EpicMorg.VGUI.Avalonia;

/// <summary>Built-in colour/metric scheme used by <see cref="VguiTheme"/>.</summary>
public enum VguiScheme
{
    /// <summary>GoldSrc / classic Steam (green-grey). Reference scheme (<c>GoldSrc.res</c>).</summary>
    GoldSrc,

    /// <summary>Dark grey Steam skin (community <c>.res</c>).</summary>
    Steam,

    /// <summary>Brown/red "Bloodlines" skin (community <c>.res</c>).</summary>
    Bloodlines,

    /// <summary>Blue-grey CSM skin with teal selection (community <c>.res</c>).</summary>
    CsmTheme,

    /// <summary>Near-black CSM skin (community <c>.res</c>).</summary>
    CsmBlack,
}

/// <summary>Valve VGUI-style theme. Add to <c>Application.Styles</c>.</summary>
/// <remarks>
/// The active scheme is either a built-in one (<see cref="Scheme"/>) or a VGUI scheme
/// <c>.res</c> file (<see cref="SchemeFile"/>, <see cref="LoadResScheme"/>). Both can be changed at runtime.
/// </remarks>
public class VguiTheme : Styles
{
    private IResourceProvider? _schemeResources;
    private VguiScheme _scheme = VguiScheme.GoldSrc;
    private string? _schemeFile;

    static VguiTheme()
    {
        // VGUI is drawn without anti-aliasing. Avalonia exposes these only as code-side
        // render options, so apply them to every top level (windows and popups); children inherit.
        Control.LoadedEvent.AddClassHandler<TopLevel>((topLevel, _) =>
        {
            TextOptions.SetTextRenderingMode(topLevel, TextRenderingMode.Alias);
            RenderOptions.SetEdgeMode(topLevel, EdgeMode.Aliased);
        });
    }

    public VguiTheme()
    {
        AvaloniaXamlLoader.Load(this);
        ApplyBuiltInScheme();
        ApplyLanguage();
    }

    /// <summary>Languages the theme's own strings (dialog buttons, edit menu) are translated to.</summary>
    public static IReadOnlyCollection<string> SupportedLanguages => (IReadOnlyCollection<string>)VguiStrings.ByLanguage.Keys;

    private IResourceProvider? _stringResources;
    private string? _language;

    /// <summary>
    /// Language of the theme's own strings as a two-letter code ("en", "ru", "uk"); null follows
    /// <see cref="System.Globalization.CultureInfo.CurrentUICulture"/>. Unsupported languages fall back
    /// to English. Applications can override any string with a resource of the same key
    /// (<c>VguiStringOk</c>, <c>VguiStringCut</c>, ...) in <c>Application.Resources</c>.
    /// </summary>
    public string? Language
    {
        get => _language;
        set
        {
            _language = value;
            ApplyLanguage();
        }
    }

    private void ApplyLanguage()
    {
        var code = (_language ?? System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName).ToLowerInvariant();
        if (!VguiStrings.ByLanguage.TryGetValue(code, out var table))
            table = VguiStrings.ByLanguage["en"];

        var strings = new ResourceDictionary();
        foreach (var (key, text) in table)
            strings[key] = text;

        var merged = Resources.MergedDictionaries;
        if (_stringResources is not null)
            merged.Remove(_stringResources);
        merged.Insert(0, strings);
        _stringResources = strings;
    }

    /// <summary>Built-in scheme. Setting it replaces any loaded <see cref="SchemeFile"/>.</summary>
    public VguiScheme Scheme
    {
        get => _scheme;
        set
        {
            _scheme = value;
            _schemeFile = null;
            ApplyBuiltInScheme();
        }
    }

    /// <summary>
    /// Path or <c>avares://</c> URI of a VGUI scheme <c>.res</c> file to use instead of the built-in scheme.
    /// </summary>
    public string? SchemeFile
    {
        get => _schemeFile;
        set
        {
            _schemeFile = value;
            if (value is null)
            {
                ApplyBuiltInScheme();
                return;
            }

            LoadResScheme(ReadAllText(value));
            _schemeFile = value;
        }
    }

    /// <summary>Applies a VGUI scheme from <c>.res</c> file contents.</summary>
    public void LoadResScheme(string resText) => SetSchemeResources(ResSchemeLoader.Load(resText));

    private const string AssetRoot = "avares://EpicMorg.VGUI.Avalonia.Theme/Schemes";

    // Every built-in scheme is a bundled .res file named after the enum value.
    private void ApplyBuiltInScheme() => LoadResScheme(ReadAllText($"{AssetRoot}/Res/{_scheme}.res"));

    private void SetSchemeResources(IResourceProvider resources)
    {
        var merged = Resources.MergedDictionaries;
        if (_schemeResources is not null)
            merged.Remove(_schemeResources);
        merged.Insert(0, resources);
        _schemeResources = resources;
    }

    private static string ReadAllText(string pathOrUri)
    {
        if (pathOrUri.StartsWith("avares://", StringComparison.OrdinalIgnoreCase))
        {
            using var stream = AssetLoader.Open(new Uri(pathOrUri));
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        return File.ReadAllText(pathOrUri);
    }
}
