using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace EpicMorg.VGUI.Avalonia.Controls;

/// <summary>Button set of a <see cref="VguiMessageBox"/>.</summary>
public enum VguiMessageBoxButtons
{
    Ok,
    OkCancel,
    YesNo,
    YesNoCancel,
}

/// <summary>Button the user chose; <see cref="None"/> when the box was closed from the title bar.</summary>
public enum VguiMessageBoxResult
{
    None,
    Ok,
    Cancel,
    Yes,
    No,
}

/// <summary>VGUI-styled replacement for <c>MessageBox.Show</c>: a small fixed-size <see cref="VguiWindow"/>.</summary>
public static class VguiMessageBox
{
    /// <summary>Button captions; set these to localize.</summary>
    public static string OkText { get; set; } = "OK";
    public static string CancelText { get; set; } = "Cancel";
    public static string YesText { get; set; } = "Yes";
    public static string NoText { get; set; } = "No";

    /// <summary>
    /// Shows the message box. With an <paramref name="owner"/> it is modal to that window and centered on it;
    /// without one it opens as a normal window.
    /// </summary>
    public static async Task<VguiMessageBoxResult> ShowAsync(
        Window? owner,
        string message,
        string? title = null,
        VguiMessageBoxButtons buttons = VguiMessageBoxButtons.Ok)
    {
        var result = VguiMessageBoxResult.None;
        var window = new VguiWindow
        {
            Title = title ?? owner?.Title ?? string.Empty,
            SizeToContent = SizeToContent.WidthAndHeight,
            CanResize = false,
            ShowMinimizeButton = false,
            ShowMaximizeButton = false,
            ShowInTaskbar = owner is null,
            MinWidth = 260,
            WindowStartupLocation = owner is null
                ? WindowStartupLocation.CenterScreen
                : WindowStartupLocation.CenterOwner,
            Icon = owner?.Icon,
        };

        var buttonRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 14, 0, 0),
        };

        void Add(string text, VguiMessageBoxResult value, bool isDefault = false, bool isCancel = false)
        {
            var button = new Button { Content = text, IsDefault = isDefault, IsCancel = isCancel };
            button.Click += (_, _) =>
            {
                result = value;
                window.Close();
            };
            buttonRow.Children.Add(button);
        }

        switch (buttons)
        {
            case VguiMessageBoxButtons.Ok:
                Add(OkText, VguiMessageBoxResult.Ok, isDefault: true, isCancel: true);
                break;
            case VguiMessageBoxButtons.OkCancel:
                Add(OkText, VguiMessageBoxResult.Ok, isDefault: true);
                Add(CancelText, VguiMessageBoxResult.Cancel, isCancel: true);
                break;
            case VguiMessageBoxButtons.YesNo:
                Add(YesText, VguiMessageBoxResult.Yes, isDefault: true);
                Add(NoText, VguiMessageBoxResult.No, isCancel: true);
                break;
            case VguiMessageBoxButtons.YesNoCancel:
                Add(YesText, VguiMessageBoxResult.Yes, isDefault: true);
                Add(NoText, VguiMessageBoxResult.No);
                Add(CancelText, VguiMessageBoxResult.Cancel, isCancel: true);
                break;
        }

        window.Content = new StackPanel
        {
            Margin = new Thickness(8, 6, 8, 4),
            Children =
            {
                new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap, MaxWidth = 420 },
                buttonRow,
            },
        };

        if (owner is not null)
        {
            await window.ShowDialog(owner);
        }
        else
        {
            var closed = new TaskCompletionSource();
            window.Closed += (_, _) => closed.TrySetResult();
            window.Show();
            await closed.Task;
        }

        return result;
    }
}
