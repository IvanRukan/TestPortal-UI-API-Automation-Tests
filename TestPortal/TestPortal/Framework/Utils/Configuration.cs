using TestPortal.TestPortalTests.Models.ConfModels;

namespace TestPortal.Framework.Utils;

public static class Configuration
{
    private const string ProjectConfigFilename = "projectConfig.json";
    private const string ResourcesFolder = "Resources";
    private static readonly Lazy<ProjectConfig> ProjectConfigLazy = new(JsonLoadHelper.LoadJson<ProjectConfig>(ResourcesFolder, ProjectConfigFilename));

    public static ProjectConfig ProjectConfig => ProjectConfigLazy.Value;
}
