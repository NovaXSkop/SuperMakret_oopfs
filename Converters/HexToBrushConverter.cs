using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SupermarketWarehouse.Converters;

/// <summary>
/// Конвертер: перетворює рядок кольору у форматі HEX (#RRGGBB)
/// на об'єкт SolidColorBrush для прив'язки до Background/Foreground у WPF.
/// Використовується для динамічного підсвічування рядків HACCP-журналу.
/// </summary>
[ValueConversion(typeof(string), typeof(SolidColorBrush))]
public class HexToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        try
        {
            // Перетворюємо рядок "#RRGGBB" на Color через WPF ColorConverter
            var color = (Color)ColorConverter.ConvertFromString(value?.ToString() ?? "#00D4AA");
            return new SolidColorBrush(color);
        }
        catch
        {
            // Повертаємо акцентний колір за замовчуванням у разі помилки
            return new SolidColorBrush(Color.FromRgb(0, 212, 170));
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
