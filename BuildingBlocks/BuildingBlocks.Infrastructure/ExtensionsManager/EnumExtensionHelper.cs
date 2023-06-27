using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

internal static class EnumExtensionHelper
{
    #region Private Methods

    /// <summary>
    /// Gets the enum types from the assemblies.
    /// </summary>
    /// <returns>An IEnumerable of enum types.</returns>
    private static IEnumerable<Type> GetEnumTypes()
    {
        return AppDomain.CurrentDomain
                        .GetAssemblies()
                        .Where(assembly => assembly.FullName.StartsWith("PenGrid") && !assembly.FullName.StartsWith("PenGrid.Api") && !assembly.FullName.StartsWith("Axxess.Framework"))
                        .SelectMany(assembly => assembly.GetTypes())
                        .Where(type => type.IsEnum);
    }

    /// <summary>
    /// Gets the enum categories as a dictionary.
    /// </summary>
    /// <returns>A dictionary with enum values as keys and CategoryAttributes as values.</returns>
    private static Dictionary<Enum, CategoryAttribute> GetEnumCategories()
    {
        return GetEnumTypes().SelectMany(GetEnumValues)
                             .ToDictionary(tuple => tuple.Value, elementSelector: GetEnumCategory);
    }

    /// <summary>
    /// Gets the enum values as a dictionary.
    /// </summary>
    /// <returns>A dictionary with enum types as keys and nested dictionaries with enum values and their corresponding long values.</returns>
    private static Dictionary<Type, Dictionary<Enum, long>> GetEnumValues()
    {
        return GetEnumTypes().ToDictionary(
            type => type,
            type => Enum.GetValues(type)
                        .Cast<Enum>()
                        .ToDictionary(
                            enumMember => enumMember,
                            enumMember => Convert.ToInt64(enumMember)));
    }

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
                           FieldInfo = enumType.GetField(enumValue.ToString())
                       });
    }

    /// <summary>
    /// Gets the CategoryAttribute for a given EnumValueTuple.
    /// </summary>
    /// <param name="tuple">The EnumValueTuple.</param>
    /// <returns>The CategoryAttribute associated with the enum value, or a default CategoryAttribute if not found.</returns>
    private static CategoryAttribute GetEnumCategory(EnumValueTuple tuple)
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

    /// <summary>
    /// Tries to get the description and name from a given attribute.
    /// </summary>
    /// <param name="attribute">The attribute to extract description and name from.</param>
    /// <param name="description">The extracted description.</param>
    /// <param name="name">The extracted name.</param>

    /// <returns><c>true</c> if the description and name were successfully extracted from the attribute; otherwise, <c>false</c>.</returns>
    private static bool TryGetDescriptionFromAttribute(Attribute attribute, out string description, out string name)
    {
        if (attribute is DescriptionAttribute)
        {
            description = (attribute as DescriptionAttribute).Description;
            name = null;
            return true;
        }
        else if (attribute is DisplayAttribute)
        {
            var displayAttribute = attribute as DisplayAttribute;
            return TryGetDescriptionFromDisplayAttribute(displayAttribute, out description, out name);
        }
        else if (attribute is DisplayNameAttribute)
        {
            description = (attribute as DisplayNameAttribute).DisplayName;
            name = null;
            return true;
        }
        else
        {
            description = null;
            name = null;
            return false;
        }
    }

    /// <summary>
    /// Tries to get the description and name from a DisplayAttribute.
    /// </summary>
    /// <param name="displayAttribute">The DisplayAttribute to extract description and name from.</param>
    /// <param name="description">The extracted description.</param>
    /// <param name="name">The extracted name.</param>
    /// <returns><c>true</c> if the description or name was successfully extracted from the DisplayAttribute; otherwise, <c>false</c>.</returns>
    private static bool TryGetDescriptionFromDisplayAttribute(DisplayAttribute displayAttribute, out string description, out string name)
    {
        description = displayAttribute.GetDescription();
        name = displayAttribute.GetName();

        if (!string.IsNullOrWhiteSpace(description))
        {
            return true;
        }

        description = name;
        if (!string.IsNullOrWhiteSpace(description))
        {
            return true;
        }

        return false;
    }

    #endregion
}
