using BuildingBlocks.Infrastructure.ExtensionsManager;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class StringExtensions
{
    private static readonly Regex SSNExpression = new(@"^\d{9}$", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex DigitsOnlyExpression = new(@"[^\d+//]", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex DecimalOnlyExpression = new(@"[^\d+//\.]", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex PhoneNumberExpression = new(@"^\d{10}$", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex ValidDateExpression = new(@"([1-9]|0[1-9]|1[012])[- /.]([1-9]|0[1-9]|[12][0-9]|3[01])[- /.](19|20)\d\d", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex ZipCodeExpression = new(@"^\s*(\d{5}|(\d{5}-\d{4}))\s*$", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly NumberFormatInfo USCurrencyFormatInfo;
    private static readonly RandomNumberGenerator RandomNumberGenerator;
    private static readonly char[] AllowedRandomCharSet;

    // From https://stackoverflow.com/a/30262676
    private static readonly Dictionary<string, string> UnsupportedCharacterReplacements = new()
    {
        ["\u2013"] = "-",   // en dash
        ["\u2014"] = "-",   // em dash
        ["\u2015"] = "-",   // horizontal bar
        ["\u2017"] = "_",   // double low line
        ["\u2018"] = "'",   // left single quotation mark
        ["\u2019"] = "'",   // right single quotation mark
        ["\u201a"] = ",",   // single low-9 quotation mark
        ["\u201b"] = "'",   // single high-reversed-9 quotation mark
        ["\u201c"] = "\"",  // left double quotation mark
        ["\u201d"] = "\"",  // right double quotation mark
        ["\u201e"] = "\"",  // double low-9 quotation mark
        ["\u2026"] = "...", // horizontal ellipsis
        ["\u2032"] = "'",   // prime
        ["\u2033"] = "\"",  // double prime
    };

    private static readonly char[] UnsupportedPathCharacters = { '\\', '/', ':', '*', '?', '"', '<', '>', '|' };

    public static Regex SSNExpression1 => SSNExpression;

    public static Regex DigitsOnlyExpression1 => DigitsOnlyExpression;

    public static Regex DecimalOnlyExpression1 => DecimalOnlyExpression;

    public static Regex PhoneNumberExpression1 => PhoneNumberExpression;

    public static Regex ValidDateExpression1 => ValidDateExpression;

    public static Regex ZipCodeExpression1 => ZipCodeExpression;

    public static NumberFormatInfo USCurrencyFormatInfo1 => USCurrencyFormatInfo;

    public static RandomNumberGenerator RandomNumberGenerator1 => RandomNumberGenerator;

    public static char[] AllowedRandomCharSet1 => AllowedRandomCharSet;

    public static Dictionary<string, string> UnsupportedCharacterReplacements1 => UnsupportedCharacterReplacements;

    public static char[] UnsupportedPathCharacters1 => UnsupportedPathCharacters;

    static StringExtensions()
    {
        var usCulture = CultureInfo.CreateSpecificCulture("en-US");
        USCurrencyFormatInfo = (NumberFormatInfo)usCulture.NumberFormat.Clone();
        USCurrencyFormatInfo.CurrencyNegativePattern = 1;

        RandomNumberGenerator = RandomNumberGenerator.Create();
        AllowedRandomCharSet = @"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray();
    }


    /// <summary>
    /// Converts the specified string to title case.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToTitleCase(this string target)
    {
        if (target.HasValue())
        {
            CultureInfo cultureInfo = CultureInfo.InvariantCulture;
            TextInfo textInfo = cultureInfo.TextInfo;

            return textInfo.ToTitleCase(target.Trim().ToLower());
        }
        return string.Empty;
    }

    /// <summary>
    /// Converts the specified string to title case, preserving acronyms.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToTitleCaseWithAcronyms(this string target)
    {
        if (target.HasValue())
        {
            CultureInfo cultureInfo = CultureInfo.InvariantCulture;
            TextInfo textInfo = cultureInfo.TextInfo;

            return textInfo.ToTitleCase(target.Trim());
        }
        return string.Empty;
    }

    /// <summary>
    /// Converts the specified string to title case with the last name in title case and the suffix in uppercase.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToLastNameTitleCase(this string target)
    {
        if (target.HasValue())
        {
            int end = target.Trim().LastIndexOf(' ');
            if (end > 0)
            {
                var suffix = target.Substring(end);
                var lastName = target.Substring(0, end).Trim();
                return lastName.ToLowerCase().ToTitleCase() + " " + suffix.ToUpperCase();
            }
            else
            {
                return target.ToTitleCase();
            }
        }
        return string.Empty;
    }


    /// <summary>
    /// Removes all non-decimal characters from the string.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToDecimalOnly(this string target)
    {
        return target.HasValue() ? DecimalOnlyExpression1.Replace(target, "") : string.Empty;
    }

    /// <summary>
    /// Removes all non-digit characters from the string.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToDigitsOnly(this string target)
    {
        return target.HasValue() ? DigitsOnlyExpression1.Replace(target, "") : string.Empty;
    }

    /// <summary>
    /// Determines whether the string contains only digits.
    /// </summary>
    [DebuggerStepThrough]
    public static bool IsDigitsOnly(this string target)
    {
        return !string.IsNullOrEmpty(target) && Regex.IsMatch(target, @"^\d+$", RegexOptions.Singleline | RegexOptions.Compiled);
    }

    /// <summary>
    /// Converts the string to uppercase.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToUpperCase(this string target)
    {
        if (target.HasValue())
        {
            return target.Trim().ToUpper();
        }
        return string.Empty;
    }

    /// <summary>
    /// Converts the string to lowercase.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToLowerCase(this string target)
    {
        if (target.HasValue())
        {
            return target.Trim().ToLower();
        }
        return string.Empty;
    }


    /// <summary>
    /// Adds a period at the end of the string if it doesn't already have one.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToInitial(this string target)
    {
        if (target.HasValue())
        {
            target = target.Trim().ToUpper();
            if (target.EndsWith("."))
            {
                return target;
            }
            else
            {
                return target + ".";
            }
        }
        return string.Empty;
    }

    /// <summary>
    /// Generates an initial name from the string by taking the first letter of the first and last names.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToInitialName(this string target)
    {
        if (target.HasValue())
        {
            var nameArray = target.Trim().ToUpper().Split(' ');
            if (nameArray.Length > 1)
            {
                return nameArray[0].Substring(0, 1) + nameArray[1].Substring(0, 1);
            }
        }
        return string.Empty;
    }


    #region Formatting

    /// <summary>
    /// Formats the string as a phone number in the format (###) ###-####.
    /// </summary>
    [DebuggerStepThrough]
    public static string ToPhone(this string target)
    {
        if (target.HasValue())
        {
            var formatted = Regex.IsMatch(target, @"^\(\d{3}\)\s\d{3}-\d+$");
            if (!formatted && target.Length == 10)
            {
                return string.Format("({0}) {1}-{2}", target.Substring(0, 3), target.Substring(3, 3), target.Substring(6, 4));
            }
            else
            {
                return target;
            }
        }
        return string.Empty;
    }

    #endregion


    /// <summary>
    /// Checks if the string has a value (not null or empty).
    /// </summary>
    [DebuggerStepThrough]
    public static bool HasValue(this string target)
    {
        return !string.IsNullOrEmpty(target);
    }

    /// <summary>
    /// Checks if the string represents a boolean value.
    /// </summary>
    [DebuggerStepThrough]
    public static bool IsBoolean(this string? target)
    {
        var result = false;
        if (bool.TryParse(target, out result))
        {
            return true;
        }
        return false;
    }


    [DebuggerStepThrough]
    public static bool ToBoolean(this string target)
    {
        var result = false;
        if (target == "0" || target == "1")
        {
            result = target == "1";
        }
        else if (bool.TryParse(target, out result))
        {
            return result;
        }
        return result;
    }

    [DebuggerStepThrough]
    public static string ReplaceAt(this string target, int index, char newChar)
    {
        if (target.Length < index)
        {
            return target;
        }
        var builder = new StringBuilder();
        for (var i = 0; i < target.Length; i++)
        {
            if (i == index)
            {
                builder.Append(newChar);
            }
            else
            {
                builder.Append(target[i]);
            }
        }
        return builder.ToString();
    }

    public static string RemoveAt(this string target, int index)
    {
        if (target.Length < index)
        {
            return target;
        }
        var builder = new StringBuilder();
        for (var i = 0; i < target.Length; i++)
        {
            if (i == index)
            {
            }
            else
            {
                builder.Append(target[i]);
            }
        }
        return builder.ToString();
    }

    [DebuggerStepThrough]
    public static bool GuidTryParse(this string s, out Guid result)
    {
        if (s == null)
            throw new ArgumentNullException("String is null in GuidTryParse()");

        try
        {
            result = new Guid(s);
            return true;
        }
        catch (FormatException)
        {
            result = Guid.Empty;
            return false;
        }
        catch (OverflowException)
        {
            result = Guid.Empty;
            return false;
        }
    }

    [DebuggerStepThrough]
    public static bool EnumTryParse<E>(this string s, out E result) where E : struct, IConvertible
    {
        try
        {
            if (typeof(E).IsEnum)
            {
                result = (E)Enum.Parse(typeof(E), s, true);
                return true;
            }
            else
            {
                throw new ArgumentException("E must be an enumerated type");
            }
        }
        catch (Exception)
        {
            result = default;
            return false;

        }
    }

    [DebuggerStepThrough]
    public static bool IsGuid(this string s)
    {
        if (s.IsNullOrEmpty())
            return false;
        try
        {
            new Guid(s);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (OverflowException)
        {
            return false;
        }
    }

    [DebuggerStepThrough]
    public static double ToCurrency(this string target)
    {
        target = target.Trim();
        if (target.StartsWith("$"))
        {
            target = target.RemoveAt(0);
        }
        double d;
        if (!double.TryParse(target, out d))
        {
            throw new InvalidCastException(target + " is an invalid double.");
        }

        return d;
    }

    [DebuggerStepThrough]
    public static decimal ToDecimalCurrency(this string target)
    {
        target = target.Trim();
        if (target.StartsWith("$"))
        {
            target = target.RemoveAt(0);
        }
        decimal d;
        if (!decimal.TryParse(target, out d))
        {
            throw new InvalidCastException(target + " is an invalid decimal.");
        }

        return d;
    }

    [DebuggerStepThrough]
    public static string ToCurrencyFormat(this double target)
    {
        return string.Format(USCurrencyFormatInfo1, "{0:c2}", target);
    }

    [DebuggerStepThrough]
    public static string ToCurrencyFormat(this decimal target)
    {
        return string.Format(USCurrencyFormatInfo1, "{0:c2}", target);
    }

    [DebuggerStepThrough]
    public static string ToCurrencyFormat(this string target)
    {
        double d = target.ToSafeDouble();
        return string.Format(USCurrencyFormatInfo1, "{0:c2}", d);
    }

    [DebuggerStepThrough]
    public static int ToInteger(this string target)
    {
        int i;
        if (!int.TryParse(target, out i))
        {
            throw new InvalidCastException(target + " is an invalid integer.");
        }
        return i;
    }

    [DebuggerStepThrough]
    public static int ToIntegerAfterNonDigitStrip(this string target)
    {
        int d = 0;
        if (target.IsNotNullOrEmpty())
        {
            target = target.ToDigitsOnly();
            if (!int.TryParse(target, out d))
            {
                return 0;
            }
        }

        return d;
    }

    [DebuggerStepThrough]
    public static ulong ToUlong(this string target)
    {
        ulong i;
        if (!ulong.TryParse(target, out i))
            throw new InvalidCastException(target + " is an invalid ulong.");

        return i;
    }

    public static bool IsInteger(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            int i;
            return int.TryParse(target, out i);
        }
        return false;
    }

    public static bool IsLong(this string target)
    {
        long i;
        return long.TryParse(target, out i);
    }

    [DebuggerStepThrough]
    public static bool IsPhone(this string target)
    {
        return !string.IsNullOrEmpty(target) && PhoneNumberExpression1.IsMatch(target);
    }

    [DebuggerStepThrough]
    public static bool IsSSN(this string target)
    {
        return !string.IsNullOrEmpty(target) && SSNExpression1.IsMatch(target);
    }

    [DebuggerStepThrough]
    public static bool IsEmptyOrSSN(this string target)
    {
        if (target.IsNullOrEmpty())
            return true;
        return SSNExpression1.IsMatch(target);
    }

    [DebuggerStepThrough]
    public static bool IsValidDate(this string target)
    {
        DateTime date;
        bool result = DateTime.TryParse(target, out date);
        return result;
    }

    [DebuggerStepThrough]
    public static bool IsZipCode(this string target)
    {
        var result = false;
        if (target.IsNotNullOrEmpty())
        {
            result = ZipCodeExpression1.IsMatch(target);
        }
        return result;
    }

    [DebuggerStepThrough]
    public static bool IsValidDateAndNotMin(this string target)
    {
        DateTime date;
        bool result = DateTime.TryParse(target, out date);
        return result && date != DateTime.MinValue;
    }

    [DebuggerStepThrough]
    public static bool IsValidPHPDate(this string target)
    {
        var result = false;
        if (target.IsNotNullOrEmpty() && target.Length == 8)
        {
            try
            {
                DateTime date;

                result = DateTime.TryParse(string.Format("{0}-{1}-{2}", target.Substring(0, 4), target.Substring(4, 2), target.Substring(6, 2)), out date);
            }
            catch (Exception)
            {
                return false;
            }
        }
        return result;
    }

    [DebuggerStepThrough]
    public static float ToFloat(this string target)
    {
        float f;
        if (!float.TryParse(target, out f))
            throw new InvalidCastException(target + " is an invalid float.");

        return f;
    }





















































    /// <summary>
    /// Converts the string to a double.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted double value.</returns>
    [DebuggerStepThrough]
    public static double ToDouble(this string target)
    {
        if (!double.TryParse(target, out double d))
            throw new InvalidCastException($"{target} is an invalid double.");

        return d;
    }

    /// <summary>
    /// Converts the string to a double after removing non-digit characters.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted double value after non-digit strip.</returns>
    [DebuggerStepThrough]
    public static double ToDoubleAfterNonDigitStrip(this string target)
    {
        double d = 0;
        if (target.IsNotNullOrEmpty())
        {
            target = target.ToDigitsOnly();
            if (!double.TryParse(target, out d))
                return 0;
        }
        return d;
    }

    /// <summary>
    /// Converts the string to a double after removing non-digit characters, supporting decimal values.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted double value after non-digit strip, supporting decimal values.</returns>
    public static double ToDoubleAfterNonDigitStripDecimal(this string target)
    {
        string numericOnly = Regex.Replace(target, "[^0-9]", "");
        double d = 0;
        decimal dc = 0;
        if (target.IsNotNullOrEmpty())
        {
            if (decimal.TryParse(numericOnly, out dc))
            {
                d = (double)dc;
            }
            else d = 0;
        }

        return d;
    }

    /// <summary>
    /// Checks if the string can be parsed to a double.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>True if the string can be parsed to a double; otherwise, false.</returns>
    [DebuggerStepThrough]
    public static bool IsDouble(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            return double.TryParse(target, out _);
        }
        return false;
    }

    /// <summary>
    /// Converts the string to a double, returning 0 if the conversion fails.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted double value or 0 if the conversion fails.</returns>
    [DebuggerStepThrough]
    public static double ToSafeDouble(this string target)
    {
        if (target.IsNotNullOrEmpty() && double.TryParse(target, out double d))
        {
            return d;
        }
        return 0;
    }

    /// <summary>
    /// Converts the string to a DateTime object.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted DateTime value.</returns>
    [DebuggerStepThrough]
    public static DateTime ToDateTime(this string target)
    {
        target = target.Replace(".", "");
        if (!DateTime.TryParse(target, out DateTime dt))
            throw new InvalidCastException($"{target} is an invalid DateTime.");
        return dt;
    }


    /// <summary>
    /// Converts the string to a DateTime object, returning DateTime.MinValue if the conversion fails.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted DateTime value or DateTime.MinValue if the conversion fails.</returns>
    [DebuggerStepThrough]
    public static DateTime ToSafeDateTime(this string target)
    {
        DateTime dt = DateTime.MinValue;
        if (target.IsNotNullOrEmpty())
        {
            DateTime.TryParse(target, out dt);
        }
        return dt;
    }

    /// <summary>
    /// Converts the string to a DateTime object in the format used by PHP (YYYYMMDD).
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted DateTime value.</returns>
    [DebuggerStepThrough]
    public static DateTime ToDateTimePHP(this string target)
    {
        if (!DateTime.TryParse($"{target.Substring(0, 4)}-{target.Substring(4, 2)}-{target.Substring(6, 2)}", out DateTime dt))
            throw new InvalidCastException($"{target} is an invalid DateTime.");

        return dt;
    }

    /// <summary>
    /// Checks if the string can be parsed to a DateTime object.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>True if the string can be parsed to a DateTime object; otherwise, false.</returns>
    [DebuggerStepThrough]
    public static bool IsDate(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            return DateTime.TryParse(target, out _);
        }
        return false;
    }

    /// <summary>
    /// Converts the string to a formatted date string.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The formatted date string.</returns>
    [DebuggerStepThrough]
    public static string ToDateTimeString(this string target)
    {
        string date = string.Empty;
        if (target.Length == 8)
        {
            var dateTime = new DateTime(int.Parse(target.Substring(0, 4)), int.Parse(target.Substring(4, 2)), int.Parse(target.Substring(6, 2)));
            date = dateTime.ToDateFormat();
        }
        return date;
    }

    /// <summary>
    /// Converts the string to a DateTime object in the format used by MySQL (YYYY-MM-DD).
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted DateTime value.</returns>
    [DebuggerStepThrough]
    public static DateTime ToMySqlDate(this string target)
    {
        if (!DateTime.TryParse(target, out DateTime dt))
            throw new InvalidCastException($"{target} is an invalid DateTime.");

        return dt;
    }

    /// <summary>
    /// Converts the string to a DateTime object in the format "yyyy/MM/dd".
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted DateTime value.</returns>
    [DebuggerStepThrough]
    public static string ToOrderedDate(this string target)
    {
        if (!DateTime.TryParse(target, out DateTime dt))
            throw new InvalidCastException($"{target} is an invalid DateTime.");

        return dt.ToString("yyyy/MM/dd");
    }

    /// <summary>
    /// Splits the string into an array using the specified separator.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <param name="separator">The separator character.</param>
    /// <returns>The array of substrings.</returns>
    [DebuggerStepThrough]
    public static string[] ToArray(this string target, char separator = ',')
    {
        return target.Split(new char[1] { separator }, StringSplitOptions.RemoveEmptyEntries);
    }

    /// <summary>
    /// Converts the string to a list of integers.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The list of integers.</returns>
    [DebuggerStepThrough]
    public static List<int> ToList(this string target)
    {
        var list = new List<int>();
        string[] array = target.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        array.ForEach(s => list.Add(s.ToInteger()));
        return list;
    }

    /// <summary>
    /// Converts the string to a Guid object.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The converted Guid value.</returns>
    [DebuggerStepThrough]
    public static Guid ToGuid(this string target)
    {
        if (string.IsNullOrEmpty(target))
        {
            return Guid.Empty;
        }
        return new Guid(target);
    }

    /// <summary>
    /// Converts the string to a list of Guid objects using the specified separator.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <param name="separator">The separator character.</param>
    /// <returns>The list of Guid objects.</returns>
    [DebuggerStepThrough]
    public static List<Guid> ToGuids(this string target, char separator = ',')
    {
        var list = new List<Guid>();
        string[] array = target.Split(new char[1] { separator }, StringSplitOptions.RemoveEmptyEntries);
        array.ForEach(a => list.Add(new Guid(a)));
        return list;
    }

    /// <summary>
    /// Checks if the string is null or empty.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>True if the string is null or empty; otherwise, false.</returns>
    [DebuggerStepThrough]
    public static bool IsNullOrEmpty(this string target)
    {
        return string.IsNullOrEmpty(target);
    }

    /// <summary>
    /// Checks if the string is not null or empty even after being trimmed.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>True if the string is not null or empty; otherwise, false.</returns>
    [DebuggerStepThrough]
    public static bool IsNotNullOrEmpty([NotNullWhen(true)] this string? target)
    {
        return !string.IsNullOrWhiteSpace(target);
    }

    /// <summary>
    /// Checks if the string is null or empty, and if it is, returns the specified default value. Otherwise, returns the string itself.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <param name="defaultValue">The default value to return if the string is null or empty.</param>
    /// <returns>The string itself if not null or empty; otherwise, the specified default value.</returns>
    [DebuggerStepThrough]
    public static string DefaultIfNullOrEmpty(this string target, string defaultValue = "")
    {
        return target.IsNullOrEmpty() ? defaultValue : target;
    }

    /// <summary>
    /// Formats the string using the specified arguments.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <param name="args">The arguments to format the string.</param>
    /// <returns>The formatted string.</returns>
    [DebuggerStepThrough]
    public static string FormatWith(this string target, params object[] args)
    {
        return string.Format(CultureInfo.CurrentCulture, target, args);
    }

    /// <summary>
    /// Checks if the original string is equal to the compare string, ignoring case and leading/trailing whitespaces.
    /// </summary>
    /// <param name="original">The original string.</param>
    /// <param name="compare">The string to compare with.</param>
    /// <returns>True if the strings are equal; otherwise, false.</returns>
    [DebuggerStepThrough]
    public static bool IsEqual(this string original, string compare)
    {
        if (original != null && compare != null)
        {
            if (original.Trim().Equals(compare.Trim(), StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Returns a substring of the original string starting from the specified start index and with the specified length.
    /// </summary>
    /// <param name="original">The original string.</param>
    /// <param name="startIndex">The start index of the substring.</param>
    /// <param name="length">The length of the substring.</param>
    /// <returns>The substring.</returns>
    [DebuggerStepThrough]
    public static string PartOfString(this string original, int startIndex, int length)
    {
        if (original.IsNotNullOrEmpty() && original.Length > length)
        {
            return original.Substring(startIndex, length);
        }
        return original;
    }







    //To write tests

    /// <summary>
    /// Joins the collection of strings using the specified delimiter.
    /// </summary>
    /// <param name="values">The collection of strings.</param>
    /// <param name="delimiter">The delimiter to join the strings.</param>
    /// <returns>The joined string.</returns>
    [DebuggerStepThrough]
    public static string Join(this IEnumerable<string> values, string delimiter)
    {
        return string.Join(delimiter, values);
    }

    /// <summary>
    /// Joins the collection of values using the specified delimiter. The value of T will be the ToString of the object.
    /// </summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="values">The collection of values.</param>
    /// <param name="delimiter">The delimiter to join the values.</param>
    /// <returns>The joined string.</returns>
    [DebuggerStepThrough]
    public static string Join<T>(this IEnumerable<T> values, string delimiter)
    {
        return string.Join(delimiter, values);
    }

    /// <summary>
    /// Cleans the string by replacing certain characters with their corresponding HTML entities.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The cleaned string.</returns>
    [DebuggerStepThrough]
    public static string Clean(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            return target.Replace("\n", " <br/> ")
                .Replace("\r", "")
                .Replace(" \"", " &#8220;")
                .Replace("\"", "&#8221;")
                .Replace(" '", " &#8216;")
                .Replace("'", "&#8217;")
                .Replace("\\", "&#92;");
        }
        return string.Empty;
    }

    /// <summary>
    /// Restores the original string by replacing certain HTML entities with their corresponding characters.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The restored string.</returns>
    [DebuggerStepThrough]
    public static string Unclean(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            return target.Replace("<br/>", "\n")
                .Replace("\r", "")
                .Replace("&#8220;", "\"")
                .Replace("&#8221;", "\"")
                .Replace("&#8216;", " '")
                .Replace("&#8217;", "'")
                .Replace("&#92;", "\\");
        }
        return string.Empty;
    }

    /// <summary>
    /// Replaces unsupported characters in the string with their corresponding replacements.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The string with replaced unsupported characters.</returns>
    [DebuggerStepThrough]
    public static string? ReplaceUnsupportedCharacters(this string target)
    {
        if (target.IsNull())
        {
            return target;
        }
        return UnsupportedCharacterReplacements1.Aggregate(target, (str, replacement) => str.Replace(replacement.Key, replacement.Value));
    }

    /// <summary>
    /// Replaces unsupported characters in the path string with underscores.
    /// </summary>
    /// <param name="target">The target path string.</param>
    /// <returns>The path string with replaced unsupported characters.</returns>
    [DebuggerStepThrough]
    public static string ReplaceUnsupportedPathCharacters(this string target)
    {
        return target.IsNull() ? target : UnsupportedPathCharacters1.Aggregate(target, (str, character) => str.Replace(character, '_'));
    }

    /// <summary>
    /// Escapes apostrophes in the string by adding a backslash before them.
    /// </summary>
    /// <param name="target">The target string.</param>
    /// <returns>The string with escaped apostrophes.</returns>
    [DebuggerStepThrough]
    public static string EscapeApostrophe(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            return target.Replace("'", "\\'");
        }
        return string.Empty;
    }
























































    [DebuggerStepThrough]
    public static string EscapeQuotes(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            return target.Replace("'", "\\'").Replace("\"", "\\\"");
        }
        return string.Empty;
    }

    [DebuggerStepThrough]
    public static bool StartsWithAny(this string input, string[] values)
    {
        bool result = false;

        foreach (string item in values)
        {
            if (input.ToLower().StartsWith(item.ToLower()))
            {
                result = true;
                break;
            }
        }

        return result;
    }

    [DebuggerStepThrough]
    public static bool ContainsAny(this string input, string[] values)
    {
        bool result = false;

        foreach (string item in values)
        {
            if (input.ToLower().Contains(item.ToLower()))
            {
                result = true;
                break;
            }
        }

        return result;
    }

    [DebuggerStepThrough]
    public static string TrimWithNullable(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            return target.Trim();
        }
        return string.Empty;
    }

    [DebuggerStepThrough]
    public static string TrimEndPeriod(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            if (target.EndsWith("."))
            {
                return target.TrimEnd('.');
            }
            else
            {
                return target;
            }
        }
        return string.Empty;
    }

    public static string GetNrsSeverityLevel(this string hippsCode)
    {
        if (hippsCode.IsNotNullOrEmpty() && hippsCode.Length == 5)
        {
            if (hippsCode.ToLower().EndsWith("s"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "1");
            }
            if (hippsCode.ToLower().EndsWith("t"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "2");
            }
            if (hippsCode.ToLower().EndsWith("u"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "3");
            }
            if (hippsCode.ToLower().EndsWith("v"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "4");
            }
            if (hippsCode.ToLower().EndsWith("w"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "5");
            }
            if (hippsCode.ToLower().EndsWith("x"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "6");
            }
        }
        return hippsCode;
    }

    public static string GetReverseNrsSeverityLevel(this string hippsCode)
    {
        if (hippsCode.IsNotNullOrEmpty() && hippsCode.Length == 5)
        {
            if (hippsCode.ToLower().EndsWith("1"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "S");
            }
            if (hippsCode.ToLower().EndsWith("2"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "T");
            }
            if (hippsCode.ToLower().EndsWith("3"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "U");
            }
            if (hippsCode.ToLower().EndsWith("4"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "V");
            }
            if (hippsCode.ToLower().EndsWith("5"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "W");
            }
            if (hippsCode.ToLower().EndsWith("6"))
            {
                return hippsCode.Remove(4, 1).Insert(4, "X");
            }
        }
        return hippsCode;
    }

    public static string PadStringNumberWithDecimal(this string target, int decimalPlaces)
    {
        if (target.IsNotNullOrEmpty())
        {
            if (target.IsDouble())
            {
                return target.ToDouble().ToString("F" + decimalPlaces);
            }
            else
            {
                return target;
            }
        }
        else
        {
            return string.Empty;
        }
    }

    public static bool Match(this string target, string pattern)
    {
        if (target.IsNotNullOrEmpty())
        {
            Regex regex = new Regex(pattern, RegexOptions.Singleline | RegexOptions.Compiled);
            return regex.Replace(target, "").Equals("");
        }
        return false;
    }

    [DebuggerStepThrough]
    public static string ToZipCodeFive(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            return target.Length > 5 ? target.Substring(0, 5) : target;
        }
        return string.Empty;
    }

    [DebuggerStepThrough]
    public static double ToNegativeDouble(this string target)
    {
        double d;
        if (!double.TryParse(target, out d))
            throw new InvalidCastException(target + " is an invalid double.");

        return d > 0 ? d * -1 : d;
    }

    [DebuggerStepThrough]
    public static bool IsValidIp(this string target)
    {
        if (System.Net.IPAddress.TryParse(target, out _))
        {
            return true;
        }
        return false;
    }

    [DebuggerStepThrough]
    public static string ToChecked(this bool @checked)
    {
        return @checked ? "checked='checked'" : string.Empty;
    }

    [DebuggerStepThrough]
    public static string ToSelected(this bool selected)
    {
        return selected ? " selected='selected'" : string.Empty;
    }

    [DebuggerStepThrough]
    public static bool IsValidPhone(this string target, int count = 10)
    {
        return !string.IsNullOrEmpty(target) && target.Length == count && Regex.IsMatch(target, @"^\d+$", RegexOptions.Singleline | RegexOptions.Compiled);
    }

    [DebuggerStepThrough]
    public static string CleanNumberString(this string strNumericValue, bool keepDecimal)
    {
        if (strNumericValue.IsNullOrEmpty()) return "0";

        string result = string.Empty;
        for (int x = 0; x < strNumericValue.Length; x++)
        {
            char c = strNumericValue[x];
            if (keepDecimal)
            {
                if (c.CompareTo('.') == 0)
                {
                    result += c;
                }
            }
            if (char.IsDigit(c))
                result += c;
        }
        // add leading zero
        if (result[0].CompareTo('.') == 0)
        {
            result = "0" + result;
        }

        return result;
    }
    [DebuggerStepThrough]
    public static bool IsValidPhoneOrEmpty(this string target, int count = 10)
    {
        if (target.IsNullOrEmpty())
            return true;

        return !string.IsNullOrEmpty(target) && target.Length == 10 && Regex.IsMatch(target, @"^\d+$", RegexOptions.Singleline | RegexOptions.Compiled);
    }

    [DebuggerStepThrough]
    public static string[] SplitOrEmpty(this string value, char separator)
    {
        if (value.IsNullOrEmpty())
            return new string[] { };
        return value.Split(new char[] { separator });
    }

    [DebuggerStepThrough]
    public static string Randomize(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            Random num = new Random();
            return new string(target.ToCharArray().OrderBy(s => num.Next(2) % 2 == 0).ToArray());
        }
        return string.Empty;
    }

    /// <summary>
    /// Determines whether the value of two string objects are different.
    /// Uses the IsEqual Method which Trims the strings and make a IgnoreCase comparison 
    /// </summary>
    /// <param name="original">String, the first string to compare, or null.</param>
    /// <param name="compare">String, the second string to compare, or null.</param>
    /// <returns>true if the value of the original is the same as the value of compare after applying a Trim and Ignore Case; otherwise, false. If both original and compare are null, method returns true.</returns>
    [DebuggerStepThrough]
    public static bool AreEqual(this string original, string compare)
    {
        return original.IsEqual(compare) == true || original == null && compare == null;
    }

    [DebuggerStepThrough]
    public static string Replace(this string target, string[] separators, string newVal)
    {
        string[] temp;

        temp = target.Split(separators, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(newVal, temp);
    }

    public static bool IsUpperCase(this string target)
    {
        var upperCasePattern = @"^[A-Z]+$";
        return Regex.IsMatch(target, upperCasePattern);
    }

    public static string ToCamelCase(this string target)
    {
        var word = target.ToPascalCase();
        return string.Concat(word.Substring(0, 1).ToLower(), word.Substring(1));
    }

    public static string ToPascalCase(this string target)
    {
        if (target.IsNullOrEmpty())
            return target;

        target = target.Replace("_", " ");
        var words = target.Split(' ');
        if (words.Length <= 1 && !words[0].IsUpperCase())
        {
            return string.Concat(words[0].Substring(0, 1).ToUpper(CultureInfo.CurrentCulture), words[0].Substring(1));
        }

        for (var i = 0; i < words.Length; i++)
        {
            if (words[i].Length <= 0)
            {
                continue;
            }
            var word = words[i];
            var restOfWord = word.Substring(1);

            if (restOfWord.IsUpperCase())
                restOfWord = restOfWord.ToLower(CultureInfo.CurrentCulture);

            var firstChar = char.ToUpper(word[0], CultureInfo.CurrentCulture);
            words[i] = string.Concat(firstChar, restOfWord);
        }
        return string.Join(string.Empty, words);
    }

    [DebuggerStepThrough]
    public static string FormatZipCode(this string value)
    {
        if (value.Length == 9)
        {
            return value.Substring(0, 5) + "-" + value.Substring(5, 4);
        }
        return value;
    }

    [DebuggerStepThrough]
    public static T ParseEnum<T>(string value)
    {
        return (T)Enum.Parse(typeof(T), value, true);
    }

    public static string Base64Encode(this string value) => Convert.ToBase64String(Encoding.UTF8.GetBytes(value));

    [DebuggerStepThrough]
    public static string ToPhoneBasedOnPhoneType(this string primaryPhone, string phoneExtension, bool hasPhoneType = true)
    {
        return !hasPhoneType ? primaryPhone : primaryPhone + (phoneExtension.IsNotNullOrEmpty() ? " x" + phoneExtension : "");
    }
    [DebuggerStepThrough]
    public static string ToPhoneType(this string phoneType)
    {
        return phoneType.IsNotNullOrEmpty() ? phoneType : "N/A";
    }

    [DebuggerStepThrough]
    public static string ToPhoneBasedOnPhoneType(this string phone, string phoneExtension, string phoneType)
    {
        if (phone == null
            || phone.Length != 10)
        {
            return string.Empty;
        }

        var phoneFormatted = $"({phone.Substring(0, 3)}) {phone.Substring(3, 3)}-{phone.Substring(6, 4)}";

        if (phoneType == null || phoneExtension == null)
        {
            return phoneFormatted;
        }

        var type = phoneType.ToLower();

        if (type == "facility" || type == "work")
        {
            phoneFormatted += $" x{phoneExtension}";
            return phoneFormatted;
        }

        return phoneFormatted;
    }

    [DebuggerStepThrough]
    public static string GetSuubmissionFormattedAnswer(this string input, int length, char paddingCharacter)
    {
        return string.IsNullOrEmpty(input) ? string.Empty : input.Trim().ToUpper().PartOfString(0, length).PadRight(length, paddingCharacter);
    }

    [DebuggerStepThrough]
    public static int ParseArrayToInteger(this string[] input, int index)
    {
        return input[index].ToInteger();
    }

    [DebuggerStepThrough]
    public static string ConvertToSqlWildCard(this string input)
    {
        return input.IsNotNullOrEmpty() ? "%" + input + "%" : "";
    }

    [DebuggerStepThrough]
    public static string ToSSN(this string target)
    {
        if (target.IsNotNullOrEmpty() && target.Length == 9)
        {
            return string.Format("{0}-{1}-{2}", target.Substring(0, 3), target.Substring(3, 2), target.Substring(5, 4));
        }
        return string.Empty;
    }

    public static string GenerateRandomString(int length)
    {
        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "length cannot be less than zero.");
        }

        const int byteSize = 0x100;

        if (byteSize < AllowedRandomCharSet1.Length)
        {
            throw new ArgumentException($"allowedChars may contain no more than {byteSize} characters.");
        }

        // Guid.NewGuid and System.Random are not particularly random. By using a
        // cryptographically-secure random number generator, the caller is always
        // protected, regardless of use.
        var result = new char[length];
        var buffer = new byte[128];
        var index = 0;
        var outOfRangeStart = byteSize - byteSize % AllowedRandomCharSet1.Length;
        while (index < length)
        {
            RandomNumberGenerator1.GetBytes(buffer);
            for (var i = 0; i < buffer.Length && index < length; ++i)
            {
                // Divide the byte into allowedCharSet-sized groups. If the
                // random value falls into the last group and the last group is
                // too small to choose from the entire allowedCharSet, ignore
                // the value in order to avoid biasing the result.

                if (outOfRangeStart <= buffer[i])
                {
                    continue;
                }

                result[index] = AllowedRandomCharSet1[buffer[i] % AllowedRandomCharSet1.Length];
                index++;
            }
        }
        return new string(result);
    }

    public static string ExtractFirstWord(this string target)
    {
        if (!target.IsNullOrEmpty())
        {
            return target.Trim().Split(' ')[0];
        }
        return string.Empty;

    }

    public static string HashToString(this string target, string hashkey)
    {
        return ToHexString(new HMACSHA512(Encoding.UTF8.GetBytes(hashkey)).ComputeHash(Encoding.UTF8.GetBytes(target)));
    }

    private static string ToHexString(byte[] hex)
    {
        if (hex?.Count() > 0)
        {
            var s = new StringBuilder();
            foreach (byte b in hex)
            {
                s.Append(b.ToString("x2"));
            }
            return s.ToString();
        }
        return string.Empty;
    }

    public static string GenerateRandomNumbers(this int numLength)
    {
        try
        {
            string numbers = "0123456789";
            Random random = new Random();
            string code = string.Empty;
            for (int i = 0; i < numLength; i++)
            {
                int tempval = random.Next(0, numbers.Length);
                code += tempval;
            }
            return code;
        }
        catch (Exception)
        {

            throw;
        }
    }

    // Generates a random string with a given size.     
    public static string GenerateRandomString(int strLength, bool lowerCase = false)
    {
        Random random = new Random();
        var builder = new StringBuilder(strLength);

        // Unicode/ASCII Letters are divided into two blocks
        // (Letters 65–90 / 97–122):   
        // The first group containing the uppercase letters and
        // the second group containing the lowercase.  

        // char is a single Unicode character  
        char offset = lowerCase ? 'a' : 'A';
        const int lettersOffset = 26; // A...Z or a..z: length = 26  

        for (var i = 0; i < strLength; i++)
        {
            var @char = (char)random.Next(offset, offset + lettersOffset);
            builder.Append(@char);
        }

        return lowerCase ? builder.ToString().ToLower() : builder.ToString();
    }



    /// <summary>
    /// Compresses a string and returns a deflate compressed, Base64 encoded string.
    /// </summary>
    /// <param name="uncompressedString">String to compress</param>
    public static string Compress(this string uncompressedString)
    {
        byte[] compressedBytes;

        using (var uncompressedStream = new MemoryStream(Encoding.UTF8.GetBytes(uncompressedString)))
        {
            using (var compressedStream = new MemoryStream())
            {
                // setting the leaveOpen parameter to true to ensure that compressedStream will not be closed when compressorStream is disposed
                // this allows compressorStream to close and flush its buffers to compressedStream and guarantees that compressedStream.ToArray() can be called afterward
                // although MSDN documentation states that ToArray() can be called on a closed MemoryStream, I don't want to rely on that very odd behavior should it ever change
                using (var compressorStream = new DeflateStream(compressedStream, CompressionLevel.Fastest, true))
                {
                    uncompressedStream.CopyTo(compressorStream);
                }
                compressedStream.Flush();
                // call compressedStream.ToArray() after the enclosing DeflateStream has closed and flushed its buffer to compressedStream
                compressedBytes = compressedStream.ToArray();
            }
        }

        return Convert.ToBase64String(compressedBytes);
    }



    /// <summary>
    /// Decompresses a deflate compressed, Base64 encoded string and returns an uncompressed string.
    /// </summary>
    /// <param name="compressedString">String to decompress.</param>
    public static string Decompress(this string compressedString)
    {
        byte[] decompressedBytes;

        var compressedStream = new MemoryStream(Convert.FromBase64String(compressedString));

        using (var decompressorStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
        {
            using (var decompressedStream = new MemoryStream())
            {
                decompressorStream.CopyTo(decompressedStream);

                decompressedBytes = decompressedStream.ToArray();
            }
        }

        return Encoding.UTF8.GetString(decompressedBytes);
    }

    public static string GetFile(this string target)
    {
        if (target.IsNotNullOrEmpty())
        {
            return string.Concat(Directory.GetCurrentDirectory(), target);
        }
        return string.Empty;
    }

    public static string ReplaceWords(this string target, Dictionary<string, string> textsToReplace)
    {
        StringBuilder sb = new StringBuilder(target);
        if (target.IsNotNullOrEmpty() && textsToReplace?.Count > 0)
        {
            foreach (var placeholder in textsToReplace)
            {
                sb.Replace(placeholder.Key, placeholder.Value);
            }
            return sb.ToString();
        }
        return string.Empty;
    }

}



