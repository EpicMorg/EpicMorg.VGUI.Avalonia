namespace EpicMorg.VGUI.Avalonia;

/// <summary>
/// Translations of the theme's own strings, exposed as resources with these keys.
/// Applications can override any key in <c>Application.Resources</c>.
/// Kept in code (not loaded XAML) so the theme stays trimming / NativeAOT safe.
/// </summary>
internal static class VguiStrings
{
    public static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> ByLanguage =
        new Dictionary<string, IReadOnlyDictionary<string, string>>
        {
            ["en"] = new Dictionary<string, string>
            {
                ["VguiStringOk"] = "OK",
                ["VguiStringCancel"] = "Cancel",
                ["VguiStringYes"] = "Yes",
                ["VguiStringNo"] = "No",
                ["VguiStringCut"] = "Cut",
                ["VguiStringCopy"] = "Copy",
                ["VguiStringPaste"] = "Paste",
            },
            ["ru"] = new Dictionary<string, string>
            {
                ["VguiStringOk"] = "OK",
                ["VguiStringCancel"] = "Отмена",
                ["VguiStringYes"] = "Да",
                ["VguiStringNo"] = "Нет",
                ["VguiStringCut"] = "Вырезать",
                ["VguiStringCopy"] = "Копировать",
                ["VguiStringPaste"] = "Вставить",
            },
            ["uk"] = new Dictionary<string, string>
            {
                ["VguiStringOk"] = "OK",
                ["VguiStringCancel"] = "Скасувати",
                ["VguiStringYes"] = "Так",
                ["VguiStringNo"] = "Ні",
                ["VguiStringCut"] = "Вирізати",
                ["VguiStringCopy"] = "Копіювати",
                ["VguiStringPaste"] = "Вставити",
            },
        };
}
