using System.Reflection;
using TestPortal.TestPortalTests.Models.Attributes;

namespace TestPortal.TestPortalTests.Utils;

public static class ColumnNameHelper
{
    public static IEnumerable<string> GetColumnNames<T>() where T : class
    {
        var properties = typeof(T).GetProperties();
        var columnNames = new List<string>();

        foreach (var property in properties)
        {
            var attribute = property.GetCustomAttribute<ColumnNameAttribute>();
            if (attribute != null)
            {
                columnNames.Add(attribute.ColumnName);
            }
        }

        return columnNames;
    }

    public static string? GetColumnName<T>(string propertyName) where T : class
    {
        var property = typeof(T).GetProperty(propertyName);

        if (property == null)
        {
            return null;
        }

        var attribute = property.GetCustomAttribute<ColumnNameAttribute>();
        return attribute?.ColumnName;
    }
}
