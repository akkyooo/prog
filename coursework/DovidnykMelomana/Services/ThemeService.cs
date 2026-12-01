using System.Windows;

namespace DovidnykMelomana.Services;

/// Перемикає кольорову тему, замінюючи словник ресурсів із кольорами.

public static class ThemeService
{
    public static readonly string[] Themes = { "Світла", "Темна" };

    public static string CurrentTheme { get; private set; } = "Світла";

    public static void Apply(string theme)
    {
        var file = theme == "Темна" ? "Themes/DarkTheme.xaml" : "Themes/LightTheme.xaml";

        // словник із кольорами теми завжди перший у App.xaml
        Application.Current.Resources.MergedDictionaries[0] = new ResourceDictionary { Source = new Uri(file, UriKind.Relative) };
        CurrentTheme = theme == "Темна" ? "Темна" : "Світла";
    }
}
