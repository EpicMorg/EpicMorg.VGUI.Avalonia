# Changelog

## 0.1.0

First preview.

- `VguiTheme`: Valve VGUI look for stock Avalonia controls — Button, CheckBox, RadioButton, TextBox,
  ComboBox, ProgressBar (segmented), TreeView, ListBox, ScrollBar, Label. Text and edges are drawn
  without anti-aliasing, like VGUI.
- Built-in schemes loaded from VGUI `.res` files: `GoldSrc` (reference), `Steam`, `Bloodlines`,
  `CsmTheme`, `CsmBlack`.
- `SchemeFile` / `LoadResScheme`: load any VGUI scheme `.res` (TrackerScheme / SourceScheme / old
  Steam skin format) at runtime.
- `VguiWindow`: VGUI window frame (title bar, caption buttons, resize grip) on top of a normal OS
  window, so maximize, Snap and monitor-splitting tools keep working.
- `GroupBox`, `SectionedListBox` with `ListSection` headers, `Bevel` (raised / sunken / etched frames).
- Demo app with a control gallery, scheme switcher and a mock of the Universal Valve Toolbox launcher.
