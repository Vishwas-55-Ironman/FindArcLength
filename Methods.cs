using System;
using System.Globalization;

namespace FindArcLength
{
    public static class Methods
    {
        /// <summary>
        /// Parses a string that can be a decimal (e.g., "1.5") or a fraction (e.g., "1 1/2" or "3/4").
        /// </summary>
        public static double ParseValue(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0;

            input = input.Trim().Replace("\"", ""); // Remove quotes if any

            // Try simple decimal parse
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double decimalValue))
            {
                return decimalValue;
            }

            // Try fraction parse (space separated)
            // Case 1: "1 1/2"
            if (input.Contains(" ") && input.Contains("/"))
            {
                var parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2)
                {
                    if (double.TryParse(parts[0], out double whole) && TryParseSimpleFraction(parts[1], out double frac))
                    {
                        return whole + frac;
                    }
                }
            }
            // Case 2: "3/4"
            else if (input.Contains("/"))
            {
                if (TryParseSimpleFraction(input, out double frac))
                {
                    return frac;
                }
            }

            return 0;
        }

        private static bool TryParseSimpleFraction(string input, out double result)
        {
            result = 0;
            var parts = input.Split('/');
            if (parts.Length == 2)
            {
                if (double.TryParse(parts[0], out double num) && double.TryParse(parts[1], out double den) && den != 0)
                {
                    result = num / den;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Calculates Arc Length: L = (Angle / 180) * PI * radius
        /// </summary>
        public static double CalculateArcLength(double value, bool isDiameter, double angleDegrees)
        {
            double radius = isDiameter ? value / 2.0 : value;
            return (angleDegrees / 180.0) * Math.PI * radius;
        }

        /// <summary>
        /// Formats a double value to a string with the specified precision (denominator).
        /// Example: 7.8539 with precision "1/16" -> "7 14/16" (or simplified)
        /// </summary>
        public static string FormatToPrecision(double value, string precision)
        {
            if (string.IsNullOrEmpty(precision) || !precision.Contains("/"))
            {
                return value.ToString("F3"); // Default to 3 decimals if no precision
            }

            // Get denominator
            string denStr = precision.Split('/')[1];
            if (!int.TryParse(denStr, out int denominator))
            {
                return value.ToString("F3");
            }

            int wholePart = (int)Math.Floor(value);
            double fractionalPart = value - wholePart;

            // Round to nearest precision unit
            int numerator = (int)Math.Round(fractionalPart * denominator);

            // Handle overflow (e.g., 15/16 rounding up to 16/16)
            if (numerator == denominator)
            {
                wholePart++;
                numerator = 0;
            }

            if (numerator == 0)
            {
                return wholePart.ToString();
            }

            // Simplify fraction
            int gcd = GetGCD(numerator, denominator);
            int simplifiedNum = numerator / gcd;
            int simplifiedDen = denominator / gcd;

            if (wholePart == 0)
            {
                return $"{simplifiedNum}/{simplifiedDen}";
            }

            return $"{wholePart} {simplifiedNum}/{simplifiedDen}";
        }

        private static int GetGCD(int a, int b)
        {
            while (b != 0)
            {
                int t = b;
                b = a % b;
                a = t;
            }
            return a;
        }
    }
}
