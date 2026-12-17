namespace TestPortal.TestPortalTests.Models.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class ColumnNameAttribute : Attribute
{
    public string ColumnName { get; }

    public ColumnNameAttribute(string columnName)
    {
        ColumnName = columnName;
    }
}
