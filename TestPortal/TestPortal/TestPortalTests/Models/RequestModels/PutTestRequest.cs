namespace TestPortal.TestPortalTests.Models.RequestModels;

public class CreateTestRequest
{
    public required string SID { get; set; }
    public required string ProjectName { get; set; }
    public required string TestName { get; set; }
    public required string MethodName { get; set; }
    public required string Env { get; set; }
    public DateTime? StartTime { get; set; }
    public string? Browser { get; set; }
}
