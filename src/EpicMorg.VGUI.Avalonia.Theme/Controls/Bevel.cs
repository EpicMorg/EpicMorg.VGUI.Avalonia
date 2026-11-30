using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace EpicMorg.VGUI.Avalonia.Controls;

/// <summary>Frame style drawn by <see cref="Bevel"/>.</summary>
public enum BevelKind
{
    /// <summary>No frame, background only.</summary>
    None,
    /// <summary>Bright top-left, dark bottom-right (buttons, thumbs).</summary>
    Raised,
    /// <summary>Dark top-left, bright bottom-right (text entries, lists, pressed buttons).</summary>
    Sunken,
    /// <summary>Dark line with a bright line offset by one pixel (group boxes, dividers).</summary>
    Etched,
    /// <summary>Single dark line on all sides.</summary>
    Flat,
    /// <summary>Raised without a bottom edge (property sheet tabs, which join the page below).</summary>
    Tab,
}

/// <summary>
/// Decorator that draws the classic VGUI 1px frames with pixel-exact filled rectangles
/// instead of strokes, so the lines stay crisp.
/// </summary>
public class Bevel : Decorator
{
    public static readonly StyledProperty<BevelKind> KindProperty =
        AvaloniaProperty.Register<Bevel, BevelKind>(nameof(Kind), BevelKind.Raised);

    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        Border.BackgroundProperty.AddOwner<Bevel>();

    public static readonly StyledProperty<IBrush?> BrightBrushProperty =
        AvaloniaProperty.Register<Bevel, IBrush?>(nameof(BrightBrush));

    public static readonly StyledProperty<IBrush?> DarkBrushProperty =
        AvaloniaProperty.Register<Bevel, IBrush?>(nameof(DarkBrush));

    static Bevel()
    {
        AffectsRender<Bevel>(KindProperty, BackgroundProperty, BrightBrushProperty, DarkBrushProperty);
        AffectsMeasure<Bevel>(KindProperty);
    }

    public BevelKind Kind
    {
        get => GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    public IBrush? Background
    {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    public IBrush? BrightBrush
    {
        get => GetValue(BrightBrushProperty);
        set => SetValue(BrightBrushProperty, value);
    }

    public IBrush? DarkBrush
    {
        get => GetValue(DarkBrushProperty);
        set => SetValue(DarkBrushProperty, value);
    }

    private Thickness Inset => Padding + Kind switch
    {
        BevelKind.None => new Thickness(0),
        BevelKind.Etched => new Thickness(2),
        BevelKind.Tab => new Thickness(1, 1, 1, 0),
        _ => new Thickness(1),
    };

    protected override Size MeasureOverride(Size availableSize)
    {
        var inset = Inset;
        if (Child is null)
            return new Size(inset.Left + inset.Right, inset.Top + inset.Bottom);

        Child.Measure(availableSize.Deflate(inset));
        return Child.DesiredSize.Inflate(inset);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Child?.Arrange(new Rect(finalSize).Deflate(Inset));
        return finalSize;
    }

    public override void Render(DrawingContext context)
    {
        var rect = new Rect(Bounds.Size);
        if (Background is { } background)
            context.FillRectangle(background, rect);

        var bright = BrightBrush;
        var dark = DarkBrush;
        switch (Kind)
        {
            case BevelKind.Raised:
                DrawFrame(context, rect, bright, dark);
                break;
            case BevelKind.Sunken:
                DrawFrame(context, rect, dark, bright);
                break;
            case BevelKind.Flat:
                DrawFrame(context, rect, dark, dark);
                break;
            case BevelKind.Tab:
                if (bright is not null)
                {
                    context.FillRectangle(bright, new Rect(0, 0, rect.Width, 1));
                    context.FillRectangle(bright, new Rect(0, 0, 1, rect.Height));
                }
                if (dark is not null)
                    context.FillRectangle(dark, new Rect(rect.Width - 1, 0, 1, rect.Height));
                break;
            case BevelKind.Etched:
                DrawFrame(context, new Rect(0, 0, rect.Width - 1, rect.Height - 1), dark, dark);
                DrawFrame(context, new Rect(1, 1, rect.Width - 1, rect.Height - 1), bright, bright);
                break;
        }
    }

    private static void DrawFrame(DrawingContext context, Rect r, IBrush? topLeft, IBrush? bottomRight)
    {
        if (r.Width <= 0 || r.Height <= 0)
            return;

        if (topLeft is not null)
        {
            context.FillRectangle(topLeft, new Rect(r.X, r.Y, r.Width, 1));
            context.FillRectangle(topLeft, new Rect(r.X, r.Y, 1, r.Height));
        }

        if (bottomRight is not null)
        {
            context.FillRectangle(bottomRight, new Rect(r.X, r.Bottom - 1, r.Width, 1));
            context.FillRectangle(bottomRight, new Rect(r.Right - 1, r.Y, 1, r.Height));
        }
    }
}
