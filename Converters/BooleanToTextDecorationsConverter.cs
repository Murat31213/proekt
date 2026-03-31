using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace mur.Converters
{
    public class BooleanToTextDecorationsConverter : IValueConverter
    {
        public static BooleanToTextDecorationsConverter Instance { get; } = new();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is true ? TextDecorations.Strikethrough : null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}