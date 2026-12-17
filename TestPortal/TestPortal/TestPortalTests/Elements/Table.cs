using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements;
using Aquality.Selenium.Elements.Interfaces;
using OpenQA.Selenium;
using TestPortal.TestPortalTests.Utils;

namespace TestPortal.TestPortalTests.Elements;

public class Table<T> : Element where T : class
{
    protected override string ElementType => "Table";
    private const string TableXPath = "//table[@class='table']";
    private readonly By rowLocator = By.XPath($"{TableXPath}//tbody/tr");
    private readonly By headerLocator = By.XPath($"{TableXPath}//tbody//th");
    private readonly By cellLocator = By.XPath(".//td");
    private readonly By firstRowCellLocator = By.XPath($"{TableXPath}//tbody/tr//td");

    public Table(By locator, string name, Aquality.Selenium.Core.Elements.ElementState state) : base(locator, name, state) { }

    public List<T> GetRows()
    {
        WaitForTableRowDisplayed();
        var headerIndexes = GetHeaderIndexes();
        var tableRows = AqualityServices.Browser.Driver.FindElements(rowLocator);
        AqualityServices.Logger.Info($"Found {tableRows.Count} rows in table");
        var rows = new List<T>();

        foreach (var row in tableRows)
        {
            try
            {
                var cells = row.FindElements(cellLocator);

                if (cells.Count == 0)
                {
                    continue;
                }

                var rowData = ParseRow(cells, headerIndexes);
                rows.Add(rowData);
            }
            catch (Exception exception)
            {
                throw new Exception($"Error parsing table row: {exception.Message}", exception);
            }
        }

        return rows;
    }

    private void WaitForTableRowDisplayed()
    {
        var tableRow = FindChildElement<ILabel>(firstRowCellLocator, "Table Row");
        tableRow.State.WaitForDisplayed();
    }

    private Dictionary<string, int> GetHeaderIndexes()
    {
        var headerElements = AqualityServices.Browser.Driver.FindElements(headerLocator);
        var indexes = new Dictionary<string, int>();
        var columnNames = ColumnNameHelper.GetColumnNames<T>();

        for (int i = 0; i < headerElements.Count; i++)
        {
            var headerText = headerElements[i].Text.Trim().ToLower();

            foreach (var columnName in columnNames)
            {
                if (headerText.Contains(columnName))
                {
                    indexes[columnName] = i;
                    break;
                }
            }
        }

        return indexes;
    }

    private T ParseRow(IReadOnlyList<IWebElement> cells, Dictionary<string, int> headerIndexes)
    {
        var instance = (T)Activator.CreateInstance(typeof(T), true)!;
        var properties = typeof(T).GetProperties();

        foreach (var property in properties)
        {
            var columnName = ColumnNameHelper.GetColumnName<T>(property.Name);

            if (columnName == null)
            {
                continue;
            }

            if (!headerIndexes.ContainsKey(columnName))
            {
                continue;
            }

            var cellIndex = headerIndexes[columnName];

            if (cellIndex >= cells.Count)
            {
                continue;
            }

            var cellValue = cells[cellIndex].Text.Trim();

            try
            {
                var value = ConvertValue(cellValue, property.PropertyType);
                property.SetValue(instance, value);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to set property '{property.Name}' with value '{cellValue}': {ex.Message}", ex);
            }
        }

        return instance;
    }

    private object? ConvertValue(string value, Type targetType)
    {
        if (string.IsNullOrEmpty(value))
        {
            return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
        }

        if (targetType == typeof(string))
        {
            return value;
        }

        if (targetType == typeof(DateTime) || targetType == typeof(DateTime?))
        {
            return ParseDateTime(value);
        }

        if (targetType == typeof(int))
        {
            return int.Parse(value);
        }

        if (targetType == typeof(long))
        {
            return long.Parse(value);
        }

        if (targetType == typeof(bool))
        {
            return bool.Parse(value);
        }

        throw new NotSupportedException($"Type '{targetType.Name}' is not supported for conversion");
    }

    private DateTime ParseDateTime(string dateTimeString)
    {
        if (string.IsNullOrEmpty(dateTimeString))
        {
            return DateTime.MinValue;
        }

        if (DateTime.TryParse(dateTimeString, out var result))
        {
            return result;
        }

        throw new Exception($"Failed to parse datetime: {dateTimeString}");
    }
}
