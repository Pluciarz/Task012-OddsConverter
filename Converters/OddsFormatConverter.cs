using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using OddsConverter.Models;

namespace OddsConverter.Converters
{
    public class OddsFormatConverter : OddsConverterBase, IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 3 && values[0] is OddsNotation inputNotation && values[1] is string oddsText && values[2] is OddsNotation outputNotation)
            {
                var prob = ConvertToProbability(oddsText, inputNotation);
                if (prob == null) return "-";

                return FormatOutput(prob.Value, outputNotation);
            }

            return "-";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
