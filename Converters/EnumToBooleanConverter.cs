using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace OddsConverter.Converters
{
    public class EnumToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null) return false;
            var enumString = parameter.ToString();
            if (enumString == null) return false;

            return value.ToString().Equals(enumString, StringComparison.OrdinalIgnoreCase);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter == null) throw new ArgumentNullException(nameof(parameter));
            var enumString = parameter.ToString();
            if (enumString == null) throw new ArgumentException("Invalid converter parameter");

            if (value is bool b && b)
            {
                return Enum.Parse(targetType, enumString);
            }

            return Binding.DoNothing;
        }
    }
}
