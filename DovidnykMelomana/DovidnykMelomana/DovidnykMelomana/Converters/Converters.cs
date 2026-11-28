using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace DovidnykMelomana.Converters;

/// true – «★», false – «☆». Використовується для позначки улюблених треків.
public class FavoriteToStarConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is true ? "★" : "☆";
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}

/// true – «так», false – «ні» для стовпця «Прослухано».
public class ListenedToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is true ? "✓ так" : "ні";
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}

/// Порожній рядок ховає елемент (наприклад, блок повідомлення про помилку).
public class EmptyToCollapsedConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        string.IsNullOrWhiteSpace(value as string) ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}
