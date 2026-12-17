using TestPortal.Framework.Utils;
using TestPortal.TestPortalTests.Models.ConfModels;

namespace TestPortal.TestPortalTests.Utils;

public static class TestDataProvider
{
    private const string ProjectConfigFilename = "testData.json";
    private const string ResourcesFolder = "Resources";
    private static readonly Lazy<TestData> TestDataLazy = new(JsonLoadHelper.LoadJson<TestData>(ResourcesFolder, ProjectConfigFilename));

    public static TestData TestData => TestDataLazy.Value;
}
