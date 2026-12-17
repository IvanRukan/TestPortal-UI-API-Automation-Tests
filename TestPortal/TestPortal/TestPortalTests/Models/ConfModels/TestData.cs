using TestPortal.TestPortalTests.Models.TestModels;

namespace TestPortal.TestPortalTests.Models.ConfModels;

public class TestData
{
    public required string Variant { get; set; }
    public required string ProjectToOpen { get; set; }
    public required ScreenshotDetails ScreenshotData { get; set; }
}
