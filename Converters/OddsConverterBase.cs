using System;
using System.Globalization;
using OddsConverter.Calculators;
using OddsConverter.Models;

namespace OddsConverter.Converters
{
    public abstract class OddsConverterBase
    {
        protected double? ConvertToProbability(string inputOdds, OddsNotation inputNotation)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(inputOdds)) return null;

                switch (inputNotation)
                {
                    case OddsNotation.Fractional:
                        var parts = inputOdds.Split('/');
                        if (parts.Length != 2) return null;
                        if (!double.TryParse(parts[0], NumberStyles.Any, CultureInfo.InvariantCulture, out var n)) return null;
                        if (!double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out var d)) return null;
                        if (d <= 0) return null;
                        return OddsCalculator.FractionalOddsToProbability(n, d);

                    case OddsNotation.Decimal:
                        if (!double.TryParse(inputOdds, NumberStyles.Any, CultureInfo.InvariantCulture, out var dec)) return null;
                        if (dec <= 0) return null;
                        return OddsCalculator.DecimalOddsToProbability(dec);

                    case OddsNotation.American:
                        if (!double.TryParse(inputOdds, NumberStyles.Any, CultureInfo.InvariantCulture, out var am)) return null;
                        return OddsCalculator.AmericanOddsToProbability(am);

                    case OddsNotation.Shares:
                        if (!double.TryParse(inputOdds, NumberStyles.Any, CultureInfo.InvariantCulture, out var s)) return null;
                        if (s < 0 || s > 100) return null;
                        return OddsCalculator.SharesToProbability(s);

                    default:
                        return null;
                }
            }
            catch
            {
                return null;
            }
        }

        protected string FormatOutput(double probability, OddsNotation outputNotation)
        {
            try
            {
                switch (outputNotation)
                {
                    case OddsNotation.Decimal:
                        var dec = OddsCalculator.ProbabilityToDecimalOdds(probability);
                        return dec.ToString("0.###", CultureInfo.InvariantCulture);

                    case OddsNotation.Fractional:
                        try
                        {
                            var frac = OddsCalculator.ProbabilityToFractionalOdds(probability);
                            return $"{(int)frac.Numerator}/{(int)frac.Denominator}";
                        }
                        catch
                        {
                            return "-";
                        }

                    case OddsNotation.American:
                        try
                        {
                            var am = OddsCalculator.ProbabilityToAmericanOdds(probability);
                            return Math.Round(am, 1).ToString("+0.#;-0.#", CultureInfo.InvariantCulture);
                        }
                        catch
                        {
                            return "-";
                        }

                    case OddsNotation.Shares:
                        var s = OddsCalculator.ProbabilityToShares(probability);
                        return Math.Round(s, 1).ToString(CultureInfo.InvariantCulture) + " ¢";

                    default:
                        return "-";
                }
            }
            catch
            {
                return "-";
            }
        }
    }

    public class OddsConverterHelper : OddsConverterBase
    {
        public double? ConvertToProbabilityPublic(string inputOdds, OddsNotation inputNotation)
            => ConvertToProbability(inputOdds, inputNotation);

        public string FormatOutputPublic(double probability, OddsNotation outputNotation)
            => FormatOutput(probability, outputNotation);
    }
}
