using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class EnumExtensions
{
    private static readonly Dictionary<Enum, CategoryAttribute>? EnumCategories;
    private static readonly Dictionary<Type, Dictionary<Enum, long>>? EnumValues;
    private static readonly Dictionary<Type, Dictionary<string, List<Enum>>>? DescriptionToEnumMap;

    [DebuggerStepThrough]
    public static List<TEnum> GetValues<TEnum>() where TEnum : IComparable, IFormattable, IConvertible
    {
        return Enum.GetValues(typeof(TEnum)).Cast<TEnum>().ToList();
    }

    [DebuggerStepThrough]
    public static Dictionary<Enum, long>? GetEnumValueMap<TEnum>() where TEnum : IComparable, IFormattable, IConvertible
    {
        return EnumValues.IsNotNullOrEmpty() ? EnumValues[typeof(TEnum)] : default;
    }


    public static Enum? GetEnumForDescription(Type enumType, string description)
    {
        return DescriptionToEnumMap.IsNotNullOrEmpty() ? DescriptionToEnumMap[enumType][description].Single() : default;
    }

    [DebuggerStepThrough]
    public static IEnumerable<int> GetIntValues<TEnum>() where TEnum : IComparable, IFormattable, IConvertible
    {
        return Enum.GetValues(typeof(TEnum)).Cast<int>();
    }

    [DebuggerStepThrough]
    public static string ToName<TEnum>(this int target, TEnum defaultValue) where TEnum : struct, Enum
    {
        return target.ToEnum(defaultValue).ToString() ?? string.Empty;
    }

    [DebuggerStepThrough]
    public static TEnum ToEnum<TEnum>(this byte target, TEnum defaultValue) where TEnum : IComparable, IFormattable, IConvertible
    {
        return target.ToString().ToEnum(defaultValue);
    }

    [DebuggerStepThrough]
    public static TEnum ToEnum<TEnum>(this int target, TEnum defaultValue) where TEnum : IComparable, IFormattable, IConvertible
    {
        return target.ToString().ToEnum(defaultValue);
    }


    [DebuggerStepThrough]
    public static TEnum ToEnum<TEnum>(this object? target, TEnum defaultValue) where TEnum : struct, Enum
    {
        return target?.ToString()!.ToEnum(defaultValue) ?? defaultValue;
    }

    [DebuggerStepThrough]
    public static TEnum ToEnum<TEnum>(this string target, TEnum defaultValue) where TEnum : IComparable, IFormattable, IConvertible
    {
        TEnum convertedValue = defaultValue;

        if (target.IsNotNullOrEmpty())
        {
            try
            {
                convertedValue = (TEnum)Enum.Parse(typeof(TEnum), target.Trim(), true);
            }
            catch (ArgumentException)
            {
                //Logger.Warning(e.Message);
            }
        }

        return convertedValue;
    }

    public static TEnum ToEnum<TEnum>(this string target) where TEnum : IComparable, IFormattable, IConvertible
    {
        return (TEnum)Enum.Parse(typeof(TEnum), target.Trim(), true);
    }


    [DebuggerStepThrough]
    public static string GetDescription<TEnum>(this TEnum? value) where TEnum : struct, Enum
    {
        if (value is Enum)
        {
            return value.GetDescription();
        }
        else
        {
            return value?.ToString() ?? string.Empty;
        }
    }


    public static string GetCategory(this Enum? value)
    {
        if (EnumCategories.IsNotNullOrEmpty())
        {
            return value is not null && EnumCategories.TryGetValue(value, out CategoryAttribute? categoryAttribute)
                ? categoryAttribute.Category
                : value?.ToString() ?? string.Empty;
        }
        return string.Empty;
    }


    [DebuggerStepThrough]
    public static string GetShortDescription<TEnum>(this TEnum? value) where TEnum : struct, Enum
    {
        if (value.IsNotNull() && value is Enum)
        {
            return value.GetShortDescription();
        }
        return value?.ToString() ?? string.Empty;
    }




    private static TAttribute? GetAttribute<TAttribute>(this Enum? value) where TAttribute : Attribute
    {
        if (value.IsNotNull())
        {
            FieldInfo? fieldInfo = value.GetType().GetField(value.ToString());
            return fieldInfo?.GetCustomAttribute<TAttribute>();
        }
        return null;
    }

    [DebuggerStepThrough]
    public static R GetEnumAttributeValue<R, A>(this Enum value, Func<A, R> fun, R defaultValue) where A : Attribute
    {
        var attribute = value.GetAttribute<A>();
        return attribute == null ? defaultValue : fun(attribute);
    }

    /// <summary>
    /// Checks if an <see cref="int"/> based enum contains a given flag
    /// </summary>
    /// <typeparam name="TEnum">The enum type</typeparam>
    /// <param name="combined">The flag enum to check on</param>
    /// <param name="flag">The enum flag to check for</param>
    /// <param name="useULong">Use true the enum is a <see cref="ulong"/>, false will assume the enum is an <see cref="int"/></param>
    /// <returns></returns>
    public static IEnumerable<ulong> FindFlags(ulong flags)
    {
        ulong potentialFlag = 1 << 0;
        for (int shift = 0;
             potentialFlag <= flags;
             shift += 1, potentialFlag = (ulong)1 << shift)
        {
            if ((flags & potentialFlag) == potentialFlag)
            {
                yield return potentialFlag;
            }
        }
    }

    /// <summary>
    /// supports int enum types
    /// </summary>
    /// <param name="flags">int</param>
    /// <returns></returns>
    public static IEnumerable<int> FindFlags(int flags)
    {
        for (int shift = 0, potentialFlag = 1 << 0;
             potentialFlag <= flags;
             shift += 1, potentialFlag = 1 << shift)
        {
            if ((flags & potentialFlag) == potentialFlag)
            {
                yield return potentialFlag;
            }
        }
    }

    public static int ChangeFlagState(this Enum value, bool state, Enum flag)
    {
        int v = Convert.ToInt32(value);
        int f = Convert.ToInt32(flag);
        if (state)
        {
            v |= f;
        }
        else
        {
            v &= f;
        }
        return v;
    }

    public static int ChangeFlagState(this int value, bool state, Enum flag)
    {
        int f = Convert.ToInt32(flag);
        if (state)
        {
            value |= f;
        }
        else
        {
            value &= ~f;
        }
        return value;
    }


    private static Func<TFrom, TTo> GenerateMethod<TFrom, TTo>()
    {
        var parameter = Expression.Parameter(typeof(TFrom));
        var convert = Expression.Convert(parameter, typeof(TTo));
        return Expression.Lambda<Func<TFrom, TTo>>(convert, parameter).Compile();
    }

    public static string GetEnumDescription(this Enum? value)
    {
        if (value.IsNotNull())
        {
            FieldInfo? fi = value.GetType().GetField(value.ToString());

            DescriptionAttribute[]? attributes =
                fi?.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

            if (attributes != null && attributes.Length > 0)
                return attributes[0].Description;
        }

        return value?.ToString() ?? string.Empty;
    }

    public static bool IsValidEnumValue<TEnum>(this TEnum value) where TEnum : Enum
    {
        return Enum.IsDefined(typeof(TEnum), value);
    }

}

