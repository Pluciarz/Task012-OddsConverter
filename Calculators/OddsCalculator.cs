using System;
using System.Collections.Generic;
using System.Text;

namespace OddsConverter.Calculators
{
    public static class OddsCalculator
    {   
        public static double DecimalOddsToProbability(double Od)
        {
            return 1 / Od;
        }

        public static double ProbabilityToDecimalOdds(double P)
        {
            return 1 / P;
        }

        public static double AmericanOddsToProbability(double Oa)
        {
            if (Oa > 0)
            {
                return 100 / (Oa + 1000);
            }
            else
            {
                return -Oa / (-Oa + 100);
            }
        }

        public static double ProbabilityToAmericanOdds(double P)
        {
            if (P < 0.5)
            {
                return 100 * ((1 - P) / P);
            }
            else
            {
                return -100 * (P / (1 - P));
            }
        }

        public static (double Numerator, double Denominator) ProbabilityToFractionalOdds(double probability)
        {
            var decimalOdds = ProbabilityToDecimalOdds(probability);
            var fractional = decimalOdds - 1.0;

            // Aproksymacja ułamka do najbliższej liczby całkowitej
            const int PRECISION = 1000; // Im większa, tym wynik będzie dokładniejszy

            var numerator = (int)Math.Round(fractional * PRECISION);
            var denominator = PRECISION;

            // Skracanie ułamka
            var gcd = GreatestCommonDivisor(numerator, denominator);
            return (numerator / gcd, denominator / gcd);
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