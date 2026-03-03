namespace CalculatriceCreditImmo.UI
{
    using System.ComponentModel;
    using System.Reflection;

    /// <summary>
    /// Extension methods for Enum types to support display formatting via Description attributes.
    /// </summary>
    public static class EnumExtensions
    {
        /// <summary>
        /// Retrieves the description from the [Description] attribute of an Enum value,
        /// or returns the enum name if no attribute is found.
        /// </summary>
        /// <param name="value">The enum value to describe.</param>
        /// <returns>The Description attribute content, or the enum name.</returns>
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }
    }
}
