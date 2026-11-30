using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Styling;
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
