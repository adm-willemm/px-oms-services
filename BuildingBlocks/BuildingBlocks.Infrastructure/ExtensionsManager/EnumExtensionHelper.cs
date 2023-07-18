using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

internal static class EnumExtensionHelper
{
    #region Private Methods

    /// <summary>
    /// Represents a tuple of an enum value and its corresponding FieldInfo.
    /// </summary>
    private struct EnumValueTuple
    {
        public Enum Value { get; set; }
        public FieldInfo FieldInfo { get; set; }
    }

    /// <summary>
    /// Gets the enum values of a specific enum type as EnumValueTuples.
    /// </summary>
    /// <param name="enumType">The enum type.</param>
    /// <returns>An IEnumerable of EnumValueTuples.</returns>
    private static IEnumerable<EnumValueTuple> GetEnumValues(Type enumType)
    {
        return enumType.GetEnumValues()
                       .Cast<Enum>()
                       .Select(enumValue => new EnumValueTuple
                       {
                           Value = enumValue,
                           FieldInfo = enumType.GetField(enumValue.ToString())!
                       });
    }


    /// <summary>
    /// Gets the CategoryAttribute for a given EnumValueTuple.
    /// </summary>
    /// <param name="tuple">The EnumValueTuple.</param>
    /// <returns>The CategoryAttribute associated with the enum value, or a default CategoryAttribute if not found.</returns>
    private static CategoryAttribute? GetEnumCategory(EnumValueTuple tuple)
    {
        var defaultCategory = tuple.Value.ToString();
        foreach (var attribute in tuple.FieldInfo.GetCustomAttributes())
        {
            if (attribute is CategoryAttribute)
            {
                return attribute as CategoryAttribute;
            }
        }
        return new CategoryAttribute(defaultCategory);
    }

    #endregion
}
