namespace BuildingBlocks.Infrastructure.ExtensionsManager
{
    using System;
    using System.Diagnostics;

    public static class StringArrayExtensions
    {
        [DebuggerStepThrough]
        public static string[] Reverse(this string[] elements)
        {
            Array.Reverse(elements);
            return elements;
        }

        [DebuggerStepThrough]
        public static string PhoneEncode(this string[] phoneNumberElements)
        {
            return phoneNumberElements.IsNotNullOrEmpty() ? string.Join("", phoneNumberElements) : string.Empty;
        }

        [DebuggerStepThrough]
        public static string AddColons(this string[] elements)
        {
            return elements.IsNotNullOrEmpty() ? string.Join(";", elements) : string.Empty;
        }
    }
}
