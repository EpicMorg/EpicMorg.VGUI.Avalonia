using Avalonia;
using Avalonia.Controls;

namespace EpicMorg.VGUI.Avalonia.Controls;

/// <summary>Data marker for a section header inside a <see cref="SectionedListBox"/>.</summary>
public sealed record ListSection(string Header);

/// <summary>
/// Non-selectable section header row ("Applications", "Tools", ...) with a divider line,
/// like VGUI's SectionedListPanel. Can be declared directly in XAML or produced from a
/// <see cref="ListSection"/> item.
/// </summary>
public class ListSectionHeader : ListBoxItem
{
    static ListSectionHeader()
    {
        FocusableProperty.OverrideDefaultValue<ListSectionHeader>(false);
        IsEnabledProperty.OverrideDefaultValue<ListSectionHeader>(false);
    }
}

/// <summary>
/// List box whose items can be interleaved with <see cref="ListSection"/> headers.
/// Headers are not selectable; every other item uses the normal <c>ItemTemplate</c>.
/// </summary>
public class SectionedListBox : ListBox
{
    protected override Type StyleKeyOverride => typeof(ListBox);

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        if (item is ListSection)
        {
            recycleKey = typeof(ListSectionHeader);
            return true;
        }

        return base.NeedsContainerOverride(item, index, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        Equals(recycleKey, typeof(ListSectionHeader))
            ? new ListSectionHeader()
            : base.CreateContainerForItemOverride(item, index, recycleKey);

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        if (container is ListSectionHeader header && item is ListSection section)
        {
            // Bypass ItemTemplate: it is meant for regular rows.
            header.Content = section.Header;
            return;
        }

        base.PrepareContainerForItemOverride(container, item, index);
    }
}
