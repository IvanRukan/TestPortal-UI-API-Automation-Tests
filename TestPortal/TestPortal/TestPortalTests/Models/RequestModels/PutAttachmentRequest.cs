namespace TestPortal.TestPortalTests.Models.RequestModels;

public class PutAttachmentRequest
{
    public required long TestId { get; set; }
    public required string ContentBase64 { get; set; }
    public required string ContentType { get; set; }
}
