using EpicMorg.VGUI.Avalonia.Controls;

namespace EpicMorg.VGUI.Avalonia.Demo;

/// <summary>Row of the launcher list.</summary>
public sealed record LaunchItem(string Name, string Glyph);

public partial class LauncherWindow : VguiWindow
{
    public LauncherWindow()
    {
        InitializeComponent();

        Tools.ItemsSource = new object[]
        {
            new ListSection("Tools"),
            new LaunchItem("Valve Hammer Editor", "H"),
            new LaunchItem("Half-Life Model Viewer", "M"),
            new LaunchItem("Half-Life FacePoser", "F"),
            new LaunchItem("QC Eyes", "Q"),
            new LaunchItem("Engine Tools", "E"),
            new LaunchItem("Run Game", "λ"),
            new ListSection("Bundled tools"),
            new LaunchItem("Retime Phoneme Util", "R"),
            new LaunchItem("SourceSDK ENV Editor", "V"),
            new ListSection("Addons"),
            new LaunchItem("7-Zip", "7"),
            new LaunchItem("Far Manager", "F"),
            new LaunchItem("Git Bash", "G"),
            new ListSection("Settings"),
            new LaunchItem("Settings", "S"),
            new LaunchItem("Edit projects", "P"),
            new LaunchItem("About", "?"),
        };
        Tools.SelectedIndex = 2;
    }
}
