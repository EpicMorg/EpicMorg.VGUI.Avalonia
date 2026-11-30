# EpicMorg.VGUI.Avalonia

Valve VGUI-style theme for [Avalonia](https://avaloniaui.net/): the GoldSrc / Steam-era look for
stock controls, a VGUI window frame, and a loader for VGUI scheme `.res` files.

[Русская версия](README.ru.md)

## Install

```
dotnet add package EpicMorg.VGUI.Avalonia
```

Requires .NET 10 and Avalonia 12.

## Use

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:vgui="using:EpicMorg.VGUI.Avalonia"
             RequestedThemeVariant="Dark">
  <Application.Styles>
    <vgui:VguiTheme Scheme="GoldSrc" />
  </Application.Styles>
</Application>
```

Stock controls (`Button`, `CheckBox`, `TextBox`, `ComboBox`, `TreeView`, ...) pick up the look
automatically. For the VGUI window frame, derive windows from `VguiWindow`:

```xml
<vgui:VguiWindow xmlns="https://github.com/avaloniaui"
                 xmlns:vgui="using:EpicMorg.VGUI.Avalonia.Controls"
                 Title="My tool">
  ...
</vgui:VguiWindow>
```

### Schemes

| Scheme | Look |
| --- | --- |
| `GoldSrc` | classic Steam / GoldSrc green-grey (reference) |
| `Steam` | dark grey Steam skin |
| `Bloodlines` | brown with dark-red selection |
| `CsmTheme` | blue-grey with teal selection |
| `CsmBlack` | near-black |

Any VGUI scheme file can be loaded too, and the scheme can be switched at runtime:

```xml
<vgui:VguiTheme SchemeFile="avares://MyApp/Assets/MyScheme.res" />
```

```csharp
theme.Scheme = VguiScheme.Steam;
theme.SchemeFile = "/path/to/TrackerScheme.res";
theme.LoadResScheme(resText);
```

### Extra controls

- `VguiWindow` — VGUI frame on top of a normal OS window (maximize, Snap and monitor-splitting
  tools keep working).
- `GroupBox` — captioned etched frame.
- `SectionedListBox` + `ListSection` — list with non-selectable section headers, like the Source SDK
  launcher.
- `Bevel` — raised / sunken / etched / flat 1px frames.

## Demo

```
dotnet run --project src/EpicMorg.VGUI.Avalonia.Demo
```

Ready-to-run NativeAOT builds of the demo (Windows x64 / x86 / ARM64, Linux x64 / ARM64,
macOS x64 / ARM64) are attached to each [release](https://github.com/EpicMorg/EpicMorg.VGUI.Avalonia/releases).
The macOS builds are not signed, so Gatekeeper asks for confirmation on first start.

## License

MIT, see [LICENSE](LICENSE). Bundled scheme files come from the community, see
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). Not affiliated with or endorsed by Valve.
