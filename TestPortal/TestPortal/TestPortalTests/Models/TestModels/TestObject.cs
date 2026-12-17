using TestPortal.TestPortalTests.Models.Attributes;

namespace TestPortal.TestPortalTests.Models.TestModels;

public class TestObject
{
    [ColumnName("name")]
    public required string Name { get; set; }

    [ColumnName("method")]
    public required string Method { get; set; }

    [ColumnName("start")]
    public required DateTime StartTime { get; set; }

    [ColumnName("end")]
    public DateTime? EndTime { get; set; }

    [ColumnName("duration")]
    public required string Duration { get; set; }

    [ColumnName("result")]
    public required string Status { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not TestObject other)
        {
            return false;
        }

        return Name == other.Name &&
               Method == other.Method &&
               StartTime == other.StartTime &&
               string.Equals(Status, other.Status, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Method, StartTime, StringComparer.OrdinalIgnoreCase.GetHashCode(Status));
    }

    public override string ToString()
    {
        return $"Name: {Name}, Method: {Method}, StartTime: {StartTime:yyyy-MM-dd HH:mm:ss}, Status: {Status}";
    }
}
