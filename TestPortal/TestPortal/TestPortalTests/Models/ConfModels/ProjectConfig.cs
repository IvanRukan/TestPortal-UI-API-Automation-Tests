using TestPortal.Framework.Models.ConfModels;
using TestPortal.Framework.Models.GenerationModels;

namespace TestPortal.TestPortalTests.Models.ConfModels;

public class ProjectConfig
{
    public required string BaseUrl { get; set; }
    public required GenerationConfig Generation { get; set; }
    public required MemoryTarget Memory { get; set; }
}
