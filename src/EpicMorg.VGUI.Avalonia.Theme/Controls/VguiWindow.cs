using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace EpicMorg.VGUI.Avalonia.Controls;

/// <summary>
/// Window with a VGUI frame instead of the OS one: raised border, title bar with icon,
/// minimize/maximize/close title buttons, resize edges and a resize grip.
/// </summary>
public class VguiWindow : Window
{
    public static readonly StyledProperty<IImage?> TitleIconProperty =
        AvaloniaProperty.Register<VguiWindow, IImage?>(nameof(TitleIcon));

    public static readonly StyledProperty<bool> ShowMinimizeButtonProperty =
        AvaloniaProperty.Register<VguiWindow, bool>(nameof(ShowMinimizeButton), true);

    public static readonly StyledProperty<bool> ShowMaximizeButtonProperty =
        AvaloniaProperty.Register<VguiWindow, bool>(nameof(ShowMaximizeButton), true);

    private static readonly (string Part, WindowEdge Edge)[] ResizeParts =
    {
        ("PART_ResizeN", WindowEdge.North),
        ("PART_ResizeS", WindowEdge.South),
        ("PART_ResizeW", WindowEdge.West),
        ("PART_ResizeE", WindowEdge.East),
        ("PART_ResizeNW", WindowEdge.NorthWest),
        ("PART_ResizeNE", WindowEdge.NorthEast),
        ("PART_ResizeSW", WindowEdge.SouthWest),
        ("PART_ResizeSE", WindowEdge.SouthEast),
        ("PART_Grip", WindowEdge.SouthEast),
    };

    /// <summary>Small (16x16) image shown at the left of the title bar.</summary>
    public IImage? TitleIcon
    {
        get => GetValue(TitleIconProperty);
        set => SetValue(TitleIconProperty, value);
    }

    public bool ShowMinimizeButton
    {
        get => GetValue(ShowMinimizeButtonProperty);
        set => SetValue(ShowMinimizeButtonProperty, value);
    }

    public bool ShowMaximizeButton
    {
        get => GetValue(ShowMaximizeButtonProperty);
        set => SetValue(ShowMaximizeButtonProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(VguiWindow);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (e.NameScope.Find<Control>("PART_TitleBar") is { } titleBar)
        {
            titleBar.PointerPressed += (_, args) =>
            {
                if (!args.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                    return;
                if (args.ClickCount == 2 && CanResize && ShowMaximizeButton)
                    ToggleMaximized();
                else
                    BeginMoveDrag(args);
            };
        }

        if (e.NameScope.Find<Button>("PART_MinimizeButton") is { } minimize)
            minimize.Click += (_, _) => WindowState = WindowState.Minimized;
        if (e.NameScope.Find<Button>("PART_MaximizeButton") is { } maximize)
            maximize.Click += (_, _) => ToggleMaximized();
        if (e.NameScope.Find<Button>("PART_CloseButton") is { } close)
            close.Click += (_, _) => Close();

        foreach (var (part, edge) in ResizeParts)
        {
            if (e.NameScope.Find<Control>(part) is not { } handle)
                continue;
            handle.PointerPressed += (_, args) =>
            {
                if (CanResize && WindowState == WindowState.Normal &&
                    args.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                {
                    BeginResizeDrag(edge, args);
                }
            };
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        // Without an explicit TitleIcon, show the window's own (taskbar) icon in the title bar.
        if (change.Property == IconProperty && !IsSet(TitleIconProperty))
            SetCurrentValue(TitleIconProperty, ToImage(Icon));
    }

    private static IImage? ToImage(WindowIcon? icon)
    {
        if (icon is null)
            return null;
        try
        {
            using var stream = new MemoryStream();
            icon.Save(stream);
            stream.Position = 0;
            return new global::Avalonia.Media.Imaging.Bitmap(stream);
        }
        catch (Exception)
        {
            return null; // icon format the decoder can't read: leave the title bar without an icon
        }
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        DisableWin11CornerRounding();
    }

    private void ToggleMaximized() =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    // VGUI frames are square; Windows 11 rounds captioned windows unless told otherwise.
    private void DisableWin11CornerRounding()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000) ||
            TryGetPlatformHandle() is not { HandleDescriptor: "HWND" } handle)
        {
            return;
        }

        const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        var preference = 1; // DWMWCP_DONOTROUND
        _ = DwmSetWindowAttribute(handle.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
    }

    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
