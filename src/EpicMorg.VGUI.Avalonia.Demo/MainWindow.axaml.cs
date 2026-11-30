using Avalonia.Controls;

namespace EpicMorg.VGUI.Avalonia.Demo;

public partial class MainWindow : EpicMorg.VGUI.Avalonia.Controls.VguiWindow
{
    public MainWindow()
    {
        InitializeComponent();

        // Built-in schemes, then any extra .res files copied next to the exe (from samples/schemes).
        var dir = Path.Combine(AppContext.BaseDirectory, "Schemes");
        var names = Enum.GetNames<VguiScheme>().ToList();
        if (Directory.Exists(dir))
            names.AddRange(Directory.GetFiles(dir, "*.res").Select(Path.GetFileName).OfType<string>().Order());
        SchemePicker.ItemsSource = names;

        SchemePicker.SelectionChanged += (_, _) =>
        {
            if (SchemePicker.SelectedItem is not string name || ActiveVguiTheme is not { } theme)
                return;
            if (Enum.TryParse<VguiScheme>(name, out var builtIn))
                theme.Scheme = builtIn;
            else
                theme.SchemeFile = Path.Combine(dir, name);
        };

        // "--scheme <name>" preselects a built-in scheme or a sample file (used for screenshots).
        var args = Environment.GetCommandLineArgs();
        var i = Array.IndexOf(args, "--scheme");
        var wanted = i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        SchemePicker.SelectedItem =
            names.FirstOrDefault(n => n == wanted || n == wanted + ".res") ?? nameof(VguiScheme.GoldSrc);

        OpenLauncher.Click += (_, _) => new LauncherWindow().Show(this);

        // "--launcher" opens the launcher mock on start (used for screenshots).
        if (args.Contains("--launcher"))
            Opened += (_, _) => new LauncherWindow().Show(this);
    }

    private static VguiTheme? ActiveVguiTheme =>
        global::Avalonia.Application.Current?.Styles.OfType<VguiTheme>().FirstOrDefault();
}
