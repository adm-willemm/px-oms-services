using System.Linq.Expressions;

namespace BuildingBlocks.Infrastructure.ExtensionsManager
{

    using System;
    using System.ComponentModel;
    using System.Data.Common;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using System.Text.Json;

    public static class ObjectExtensions
    {
        public static object ChangeTypeTo<T>(this object value)
        {
            Type conversionType = typeof(T);
            return value.ChangeTypeTo(conversionType);
        }

        public static object ChangeTypeTo(this object value, Type conversionType)
        {
            if (conversionType == null)
                throw new ArgumentNullException("conversionType");

            if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
            {
                if (value == null)
                    return null;

                NullableConverter nullableConverter = new NullableConverter(conversionType);
                conversionType = nullableConverter.UnderlyingType;
            }
            else if (conversionType == typeof(Guid))
            {
                return new Guid(value.ToString());
            }
            else if (conversionType == typeof(long) && value.GetType() == typeof(int))
            {
                throw new InvalidOperationException("Can't convert an Int64 (long) to Int32(int). If you're using SQLite - this is probably due to your PK being an INTEGER, which is 64bit. You'll need to set your key to long.");
            }

            return Convert.ChangeType(value, conversionType);
        }

        /// <summary>
        /// Uses a reflection to get the value of a property from an object. Only use this if it object is an anonymous type.
        /// </summary>
        /// <typeparam name="T">The type of the property being returned</typeparam>
        /// <param name="obj">The object that contains the property</param>
        /// <param name="propertyName">The name of the property</param>
        /// <returns>Returns the property from the object or T's default if it cannot be found</returns>
        public static T GetProperty<T>(this object obj, string propertyName)
        {
            if (obj != null)
            {
                try
                {
                    PropertyInfo info = obj.GetType().GetProperty(propertyName);
                    if (info != null)
                    {
                        var value = info.GetValue(obj, null);
                        if (value is T)
                        {
                            return (T)Convert.ChangeType(value, typeof(T));
                        }
                        else
                        {
                            return default;
                        }
                    }
                    else
                    {
                        return default;
                    }
                }
                catch (InvalidCastException)
                {
                    return default;
                }
            }
            return default;
        }

        /// <summary>
        /// Uses a delegate to more efficiently get the value of a property from an explicitly defined class.
        /// </summary>
        /// <typeparam name="T">The type of object that contains the property</typeparam>
        /// <typeparam name="K">The type of the property being returned</typeparam>
        /// <param name="obj">The object that contains the property</param>
        /// <param name="propertyName">The name of the property</param>
        /// <returns>Returns the property from the object or K's default if it cannot be found</returns>
        public static K GetProperty<T, K>(this T obj, string propertyName) where T : class, new()
        {
            try
            {
                PropertyInfo info = obj.GetType().GetProperty(propertyName);
                if (info != null)
                {
                    MethodInfo method = info.GetAccessors().First();
                    Func<T, K> propertyDelegate = (Func<T, K>)Delegate.CreateDelegate(typeof(Func<T, K>), method);

                    var value = propertyDelegate(obj);
                    if (value is K)
                    {
                        return (K)Convert.ChangeType(value, typeof(K));
                    }
                    else
                    {
                        return default;
                    }
                }
                else
                {
                    return default;
                }
            }
            catch (InvalidCastException)
            {
                return default;
            }
        }

        public static string ToSafeString(this object value)
        {
            return (value ?? string.Empty).ToString();
        }

        public static T Load<T>(this DbDataReader reader, T item)
        {
            Type iType = typeof(T);

            FieldInfo[] cachedFields = iType.GetFields();
            PropertyInfo[] cachedProps = iType.GetProperties();

            PropertyInfo currentProp;
            FieldInfo currentField = null;

            for (int i = 0; i < reader.FieldCount; i++)
            {
                string pName = reader.GetName(i);
                currentProp = cachedProps.SingleOrDefault(x => x.Name.Equals(pName, StringComparison.InvariantCultureIgnoreCase));

                if (currentProp == null)
                    currentField = cachedFields.SingleOrDefault(x => x.Name.Equals(pName, StringComparison.InvariantCultureIgnoreCase));
                if (currentProp == null && currentField == null)
                    continue;
                var val = reader.GetValue(i);
                if (currentProp != null && !DBNull.Value.Equals(val))
                {
                    Type valueType = val.GetType();
                    if (valueType == typeof(bool))
                    {
                        string value = val.ToString();
                        currentProp.SetValue(item, value == "1" || value == "True", null);
                    }
                    else if (currentProp.PropertyType == typeof(Guid))
                    {
                        currentProp.SetValue(item, reader.GetGuid(i), null);
                    }
                    else if (IsNullableEnum(currentProp.PropertyType))
                    {
                        var nullEnumObjectValue = Enum.ToObject(Nullable.GetUnderlyingType(currentProp.PropertyType), val);
                        currentProp.SetValue(item, nullEnumObjectValue, null);
                    }
                    else if (currentProp.PropertyType.IsEnum)
                    {
                        var enumValue = Enum.ToObject(currentProp.PropertyType, val);
                        currentProp.SetValue(item, enumValue, null);
                    }
                    else
                    {
                        //var val = reader.GetValue(i);
                        // var valType = val.GetType();
                        if (currentProp.PropertyType.IsAssignableFrom(valueType))
                        {
                            currentProp.SetValue(item, val, null);
                        }
                        else
                        {
                            currentProp.SetValue(item, val.ChangeTypeTo(currentProp.PropertyType), null);
                        }
                    }
                }
                else if (currentField != null && !DBNull.Value.Equals(val))
                {
                    Type valueType = val.GetType();
                    if (valueType == typeof(bool))
                    {
                        string value = val.ToString();
                        currentField.SetValue(item, value == "1" || value == "True");
                    }
                    else if (currentField.FieldType == typeof(Guid))
                    {
                        currentField.SetValue(item, reader.GetGuid(i));
                    }
                    else if (IsNullableEnum(currentField.FieldType))
                    {
                        var nullEnumObjectValue = Enum.ToObject(Nullable.GetUnderlyingType(currentField.FieldType), val);
                        currentField.SetValue(item, nullEnumObjectValue);
                    }
                    else
                    {
                        // var val = reader.GetValue(i);
                        // var valType = val.GetType();
                        if (currentField.FieldType.IsAssignableFrom(valueType))
                        {
                            currentField.SetValue(item, val);
                        }
                        else
                        {
                            currentField.SetValue(item, val.ChangeTypeTo(currentField.FieldType));
                        }
                    }
                }
            }
            return item;
        }

        internal static bool IsNullableEnum(Type type)
        {
            var enumType = Nullable.GetUnderlyingType(type);

            return enumType != null && enumType.IsEnum;
        }


        public static string GetStyle(this object htmlAttributes)
        {
            var attributes = new StringBuilder();
            if (htmlAttributes != null)
            {
                foreach (var prop in htmlAttributes.GetType().GetProperties())
                {
                    attributes.AppendFormat("{0}='{1}' ", prop.Name.Replace("_", "-"), prop.GetValue(htmlAttributes, null));
                }
            }
            return attributes.ToString();
        }

        public static T CreateDelegate<T>(this MethodInfo method) where T : class
        {
            return Delegate.CreateDelegate(typeof(T), method) as T;
        }

        public static PropertyInfo GetPropertyInfo<S, T>(this Expression<Func<S, T>> propertySelector)
        {
            var body = propertySelector.Body as MemberExpression;
            if (body == null)
            {
                throw new MissingMemberException("Member does not exist.");
            }

            return body.Member as PropertyInfo;
        }

        public static bool HasProperty(this object obj, string propertyName)
        {
            if (obj == null || propertyName == null)
                return false;

            return obj.GetType().GetProperty(propertyName) != null;
        }

        public static object GetPropValue(this object src, string propName)
        {
            return src.GetType().GetProperty(propName)?.GetValue(src, null);
        }

        public static byte[] SerializeEncoding<T>(this T message)
        {
            if (message != null)
            {
                return Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            }
            return null;
        }


    }
}
