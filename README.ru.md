# EpicMorg.VGUI.Avalonia

Тема в стиле Valve VGUI для [Avalonia](https://avaloniaui.net/): вид GoldSrc / старого Steam для
стандартных контролов, VGUI-рамка окна и загрузчик схем VGUI из `.res`-файлов.

[English version](README.md)

## Установка

```
dotnet add package EpicMorg.VGUI.Avalonia
```

Нужны .NET 10 и Avalonia 12.

## Использование

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:vgui="using:EpicMorg.VGUI.Avalonia"
             RequestedThemeVariant="Dark">
  <Application.Styles>
    <vgui:VguiTheme Scheme="GoldSrc" />
  </Application.Styles>
</Application>
```

Стандартные контролы (`Button`, `CheckBox`, `TextBox`, `ComboBox`, `TreeView` и т.д.) получают вид
автоматически. Для VGUI-рамки окна наследуйте окна от `VguiWindow`:

```xml
<vgui:VguiWindow xmlns="https://github.com/avaloniaui"
                 xmlns:vgui="using:EpicMorg.VGUI.Avalonia.Controls"
                 Title="My tool">
  ...
</vgui:VguiWindow>
```

### Схемы

| Схема | Вид |
| --- | --- |
| `GoldSrc` | классический Steam / GoldSrc, серо-зелёный (эталон) |
| `Steam` | тёмно-серый скин Steam |
| `Bloodlines` | коричневый с тёмно-красным выделением |
| `CsmTheme` | серо-синий с бирюзовым выделением |
| `CsmBlack` | почти чёрный |

Можно загрузить любой файл схемы VGUI и переключать схему на лету:

```xml
<vgui:VguiTheme SchemeFile="avares://MyApp/Assets/MyScheme.res" />
```

```csharp
theme.Scheme = VguiScheme.Steam;
theme.SchemeFile = "/path/to/TrackerScheme.res";
theme.LoadResScheme(resText);
```

### Дополнительные контролы

- `VguiWindow` — VGUI-рамка поверх обычного окна ОС (разворот, Snap и делители мониторов работают).
- `GroupBox` — рамка с заголовком.
- `SectionedListBox` + `ListSection` — список с заголовками разделов, как в Source SDK launcher.
- `Bevel` — выпуклые, вдавленные, гравированные и плоские рамки в 1px.

## Демо

```
dotnet run --project src/EpicMorg.VGUI.Avalonia.Demo
```

Готовые NativeAOT-сборки демо (Windows x64 / x86 / ARM64, Linux x64 / ARM64, macOS x64 / ARM64)
прикладываются к каждому [релизу](https://github.com/EpicMorg/EpicMorg.VGUI.Avalonia/releases).
Сборки для macOS не подписаны, поэтому при первом запуске Gatekeeper попросит подтверждение.

## Лицензия

MIT, см. [LICENSE](LICENSE). Схемы в комплекте — от сообщества, см.
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). Проект не связан с Valve.
