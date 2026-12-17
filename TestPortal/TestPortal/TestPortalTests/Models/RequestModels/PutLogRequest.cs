namespace TestPortal.TestPortalTests.Models.RequestModels;

public class PutLogRequest
{
    public required long TestId { get; set; }
    public required string Content { get; set; }
    public bool IsException { get; set; } = false;
}
