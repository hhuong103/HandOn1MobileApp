using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HandOn1MobileApp.Converters
{
    public class CompletedToTextDecorationsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is bool done && done
                ? TextDecorations.Strikethrough
                : TextDecorations.None;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
