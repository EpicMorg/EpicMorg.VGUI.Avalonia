using Avalonia.Controls;
using Avalonia.Platform.Storage;
using EpicMorg.VGUI.Avalonia.Controls;

namespace EpicMorg.VGUI.Avalonia.Demo;

public partial class MainWindow : VguiWindow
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
            StatusScheme.Text = $"Scheme: {name}";
        };

        MenuOpenScheme.Click += async (_, _) => await OpenSchemeFileAsync();
        MenuExit.Click += (_, _) => Close();
        MenuAbout.Click += async (_, _) => await VguiMessageBox.ShowAsync(this,
            "EpicMorg.VGUI.Avalonia demo.\nValve VGUI-style theme for Avalonia.", "About");

        ShowInfo.Click += async (_, _) =>
        {
            var result = await VguiMessageBox.ShowAsync(this, "The map has been compiled.", "Compile");
            DialogResult.Text = $"Result: {result}";
        };
        ShowQuestion.Click += async (_, _) =>
        {
            var result = await VguiMessageBox.ShowAsync(this,
                "Save changes to c1a0.vmf before closing?", "Hammer", VguiMessageBoxButtons.YesNoCancel);
            DialogResult.Text = $"Result: {result}";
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

        // "--lang <code>" forces the theme's string language (en / ru / uk).
        var l = Array.IndexOf(args, "--lang");
        if (l >= 0 && l + 1 < args.Length && ActiveVguiTheme is { } langTheme)
            langTheme.Language = args[l + 1];

        // Screenshot helpers: "--tab <index>", "--menu" (opens File), "--msgbox".
        var t = Array.IndexOf(args, "--tab");
        if (t >= 0 && t + 1 < args.Length && int.TryParse(args[t + 1], out var tab))
            Tabs.SelectedIndex = tab;
        if (args.Contains("--menu"))
            Opened += (_, _) => FileMenu.Open();
        if (args.Contains("--msgbox"))
            Opened += async (_, _) => await VguiMessageBox.ShowAsync(this,
                "Save changes to c1a0.vmf before closing?", "Hammer", VguiMessageBoxButtons.YesNoCancel);
    }

    private async Task OpenSchemeFileAsync()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open VGUI scheme",
            AllowMultiple = false,
            FileTypeFilter = [new FilePickerFileType("VGUI scheme") { Patterns = ["*.res"] }],
        });
        if (files is not [var file] || file.TryGetLocalPath() is not { } path || ActiveVguiTheme is not { } theme)
            return;

        try
        {
            theme.SchemeFile = path;
            StatusScheme.Text = $"Scheme: {Path.GetFileName(path)}";
        }
        catch (Exception ex)
        {
            await VguiMessageBox.ShowAsync(this, $"Can't load the scheme:\n{ex.Message}", "Open scheme");
        }
    }

    private static VguiTheme? ActiveVguiTheme =>
        global::Avalonia.Application.Current?.Styles.OfType<VguiTheme>().FirstOrDefault();
}
