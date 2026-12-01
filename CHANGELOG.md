# Changelog

## Unreleased

- Fix: the out-of-focus selection color (`SelectionBG2`) is now decided by whether the list / tree has
  keyboard focus, not the selected item; a focused list no longer shows its selection as inactive.

## 0.2.0

- Menu, context menu and menu flyouts (Cut / Copy / Paste in text boxes) in VGUI style:
  `Menu.FgColor`, `Menu.ArmedBgColor`, `Menu.DividerColor`, raised popup.
- `TabControl` styled as a VGUI property sheet (`PropertySheet.TextColor` / `SelectedTextColor`).
- `Slider` with VGUI track, nob and ticks (`SliderTrackColor`, `Slider.NobColor`, `SliderTickColor`).
- `HyperlinkButton` as VGUI URL label, VGUI `ToolTip`, new `StatusBar` control.
- `VguiMessageBox.ShowAsync`: VGUI replacement for `MessageBox.Show` (OK / OK-Cancel / Yes-No /
  Yes-No-Cancel, localizable button captions).
- Disabled text drawn inset (`DisabledFgColor1` over a 1px `DisabledFgColor2` shadow) on labels,
  buttons, check boxes and radio buttons.
- Lists and trees use `ListPanel.SelectedOutOfFocusBgColor` (`SelectionBG2`) for the selection when
  they don't have keyboard focus.
- `VguiWindow` shows the window's `Icon` in the title bar when `TitleIcon` isn't set.
- `Bevel` gets a `Tab` kind (raised without a bottom edge).
- Translations of the theme's own strings (dialog buttons, text box edit menu): English, Russian,
  Ukrainian. `VguiTheme.Language` picks one (default: `CurrentUICulture`); applications can override
  any string by key (`VguiStringOk`, `VguiStringCut`, ...) in `Application.Resources`.
- Trimming / NativeAOT compatible (`IsAotCompatible`); CI publishes the demo as NativeAOT on Linux.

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
