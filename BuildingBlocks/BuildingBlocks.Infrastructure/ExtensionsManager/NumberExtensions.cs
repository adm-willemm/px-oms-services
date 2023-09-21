using BuildingBlocks.Domain.Entities;
using Newtonsoft.Json.Linq;
using System.IO;
using System;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class NumberExtensions
{
    #region Public Methods

    /// <summary>
    /// Checks if an integer is a power of two.
    /// </summary>
    /// <param name="x">The integer to check.</param>
    /// <returns><c>true</c> if the integer is a power of two; otherwise, <c>false</c>.</returns>
    public static bool IsPowerOfTwo(this int x)
    {
        return x > 0 && (x & x - 1) == 0;
    }

    /// <summary>
    /// Converts an integer to a boolean value.
    /// </summary>
    /// <param name="x">The integer to convert.</param>
    /// <returns><c>true</c> if the integer is equal to 1; otherwise, <c>false</c>.</returns>
    public static bool ToBoolean(this int x)
    {
        return x == 1;
    }

    /// <summary>
    /// Formats a decimal integer to a binary list.
    /// </summary>
    /// <param name="number">The decimal integer to format.</param>
    /// <returns>A list of integers representing the binary digits of the input number.</returns>
    public static List<int> FormatDecimalIntegerToBinaryList(this int number)
    {
        string binary = Convert.ToString(number, 2);
        int startIndex = 0;
        List<int> list = new List<int>();
        for (int i = binary.Length - 1; i >= 0; i--)
        {
            if (binary[i] == '1')
            {
                list.Add(startIndex);
            }
            startIndex++;
        }
        return list;
    }

    /// <summary>
    /// Converts a decimal number to a short decimal string format.
    /// </summary>
    /// <param name="target">The decimal number to convert.</param>
    /// <returns>A string representation of the decimal number in the format "$0.00".</returns>
    public static string ToShortDecimal(this decimal target)
    {
        return string.Format("${0:#0.00}", target);
    }

    /// <summary>
    /// Converts a decimal number to a rounded decimal string format.
    /// </summary>
    /// <param name="target">The decimal number to convert.</param>
    /// <returns>A string representation of the decimal number in the format "0.##".</returns>
    public static string ToRoundedDecimal(this decimal target)
    {
        return string.Format("{0:#0.##}", target);
    }

    /// <summary>
    /// Rounds a decimal number to the nearest multiple of an interval.
    /// </summary>
    /// <param name="target">The decimal number to round.</param>
    /// <param name="interval">The interval to round to.</param>
    /// <param name="roundDownAtMidpoint">Indicates whether to round down when the number is exactly at the midpoint between intervals.</param>
    /// <returns>The rounded decimal number.</returns>
    public static decimal RoundFromInterval(this decimal target, decimal interval, bool roundDownAtMidpoint = false)
    {
        if (interval == 0 || target % interval == 0)
        {
            return target; // Treat zero as no rounding to apply.
        }
        var diff = target % interval;
        var midpoint = interval / 2;
        if (diff <= midpoint || interval % 2 == 0 && diff == midpoint && roundDownAtMidpoint)
        {
            return target.FloorFromInterval(interval);
        }
        else
        {
            return target.CeilingFromInterval(interval);
        }
    }

    /// <summary>
    /// Rounds up a decimal number to the nearest multiple of an interval.
    /// </summary>
    /// <param name="target">The decimal number to round.</param>
    /// <param name="interval">The interval to round to.</param>
    /// <returns>The rounded decimal number.</returns>
    public static decimal CeilingFromInterval(this decimal target, decimal interval)
    {
        if (interval == 0 || target % interval == 0)
        {
            return target; // Treat zero as no rounding to apply.
        }
        var diff = interval - target % interval;
        return target + diff;
    }

    /// <summary>
    /// Rounds down a decimal number to the nearest multiple of an interval.
    /// </summary>
    /// <param name="target">The decimal number to round.</param>
    /// <param name="interval">The interval to round to.</param>
    /// <returns>The rounded decimal number.</returns>
    public static decimal FloorFromInterval(this decimal target, decimal interval)
    {
        if (interval == 0 || target % interval == 0)
        {
            return target; // Treat zero as no rounding to apply.
        }
        var diff = target % interval;
        return target - diff;
    }

    /// <summary>
    /// Checks if a decimal number is not equal to zero.
    /// </summary>
    /// <param name="target">The decimal number to check.</param>
    /// <returns><c>true</c> if the decimal number is not equal to zero; otherwise, <c>false</c>.</returns>
    public static bool IsNotZero(this decimal target)
    {
        return target != decimal.Zero;
    }

    /// <summary>
    /// Checks if a decimal number is equal to zero.
    /// </summary>
    /// <param name="target">The decimal number to check.</param>
    /// <returns><c>true</c> if the decimal number is equal to zero; otherwise, <c>false</c>.</returns>
    public static bool IsZero(this decimal target)
    {
        return target == decimal.Zero;
    }

    /// <summary>
    /// Compares two decimal numbers for equivalency with a specified precision.
    /// </summary>
    /// <param name="target">The first decimal number to compare.</param>
    /// <param name="other">The second decimal number to compare.</param>
    /// <param name="precision">The number of decimal places to consider in the comparison.</param>
    /// <returns><c>true</c> if the decimal numbers are almost equal within the specified precision; otherwise, <c>false</c>.</returns>
    public static bool IsAlmostEqualTo(this decimal target, decimal other, int precision)
    {
        return Math.Round(target, precision) - Math.Round(other, precision) == 0;
    }

    /// <summary>
    /// Converts a one-based numeric Excel column index into an alphabetic Excel index for formula usage.
    /// </summary>
    /// <remarks>
    /// The maximum value from this helper is 26^2 (676), but Excel can only support 256 columns (alphanumeric index is IV).
    /// </remarks>
    /// <param name="i">The one-based index of the Excel column.</param>
    /// <returns>The alphabetic Excel column index.</returns>
    public static string ToExcelFormulaColumn(this int i)
    {
        var columnLetter = i < 26
            ? ((char)('A' + i)).ToString() : ((char)('A' + (int)Math.Floor(i / 26m) - 1)).ToString() + ((char)('A' + i % 26)).ToString();
        return columnLetter;
    }

    public static string ToEnumString<TEnum>(this int intValue)
        where TEnum : Enum
    {
        if (!typeof(TEnum).IsEnum)
        {
            throw new ArgumentException($"{typeof(TEnum).FullName} is not an enum type.");
        }

        return Enum.GetName(typeof(TEnum), intValue)!;
    }
    #endregion
}

