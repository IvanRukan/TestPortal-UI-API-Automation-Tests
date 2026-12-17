using Aquality.Selenium.Browsers;
using TestPortal.Framework.Utils;

namespace TestPortal.Framework.Tests;

public abstract class BaseTest
{
    [SetUp]
    public void SetUp()
    {
        AqualityServices.Logger.Info($"Starting test: {TestContext.CurrentContext.Test.Name}");
        LogCaptureHelper.StartCapture();
    }

    [TearDown]
    public void TearDown()
    {
        AqualityServices.Logger.Info("Starting test teardown");

        if (AqualityServices.IsBrowserStarted)
        {
            AqualityServices.Browser.Quit();
        }

        AqualityServices.Logger.Info("Test teardown completed");
        AqualityServices.Logger.Info($"Finished test: {TestContext.CurrentContext.Test.Name}");
    }
}
