using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using OddsConverter.Models;

namespace OddsConverter.Converters
{
    public class PayoutConverter : OddsConverterBase, IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 3 && values[0] is OddsNotation inputNotation && values[1] is string oddsText && values[2] is string sizeText && parameter is string outputType && !string.IsNullOrEmpty(outputType))
            {
                if (!double.TryParse(sizeText, NumberStyles.Any, CultureInfo.InvariantCulture, out var size))
                    return "-";

                var prob = ConvertToProbability(oddsText, inputNotation);
                if (prob == null) return "-";

                double decimalOdds;
                try
                {
                    decimalOdds = OddsConverter.Calculators.OddsCalculator.ProbabilityToDecimalOdds(prob.Value);
                }
                catch
                {
                    return "-";
                }

                var payout = decimalOdds * size;
                var win = payout - size;

                if (outputType == "Payout")
                {
                    return "$" + Math.Round(payout, 2).ToString("0.##", CultureInfo.InvariantCulture);
                }

                if (outputType == "Win")
                {
                    return "$" + Math.Round(win, 2).ToString("0.##", CultureInfo.InvariantCulture);
                }
            }

            return "-";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
