using System;
using System.Collections.Generic;
using System.Text;

namespace OddsConverter.Calculators
{
    public static class OddsCalculator
    {   
        public static double DecimalOddsToProbability(double od)
        {
            if (od <= 0)
                throw new ArgumentException("Decimal odds must be greater than zero.", nameof(od));

            return 1.0 / od;
        }

        public static double ProbabilityToDecimalOdds(double p)
        {
            if (p <= 0 || p >= 1)
                throw new ArgumentException("Probability must be between 0 and 1 (exclusive).", nameof(p));

            return 1.0 / p;
        }

        public static double AmericanOddsToProbability(double oa)
        {
            if (oa > 0)
            {
                return 100.0 / (oa + 100.0);
            }

            return -oa / (-oa + 100.0);
        }

        public static double ProbabilityToAmericanOdds(double p)
        {
            if (p <= 0 || p >= 1)
                throw new ArgumentException("Probability must be between 0 and 1 (exclusive).", nameof(p));

            if (p < 0.5)
            {
                return 100.0 * ((1.0 - p) / p);
            }

            return -100.0 * (p / (1.0 - p));
        }

        public static double FractionalOddsToProbability(double numerator, double denominator)
        {
            if (denominator <= 0 || numerator < 0)
                throw new ArgumentException("Invalid fractional odds parts.");

            return denominator / (numerator + denominator);
        }

        public static (double Numerator, double Denominator) ProbabilityToFractionalOdds(double probability)
        {
            if (probability <= 0 || probability >= 1)
                throw new ArgumentException("Probability must be between 0 and 1 (exclusive).", nameof(probability));

            var decimalOdds = ProbabilityToDecimalOdds(probability);
            var fractional = decimalOdds - 1.0;

            const int PRECISION = 1000;
            var numerator = (int)Math.Round(fractional * PRECISION);
            var denominator = PRECISION;

            var gcd = GreatestCommonDivisor(numerator, denominator);
            numerator /= gcd;
            denominator /= gcd;

            return (numerator, denominator);
        }

        private static int GreatestCommonDivisor(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            if (a == 0) return b;
            if (b == 0) return a;

            while (b != 0)
            {
                var t = b;
                b = a % b;
                a = t;
            }

            return a;
        }

        public static double SharesToProbability(double shares)
        {
            return shares / 100.0;
        }

        public static double ProbabilityToShares(double probability)
        {
            return probability * 100.0;
        }
    }
}