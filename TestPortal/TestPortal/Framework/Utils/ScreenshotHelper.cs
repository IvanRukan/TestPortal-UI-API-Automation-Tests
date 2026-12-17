using Aquality.Selenium.Browsers;

namespace TestPortal.Framework.Utils
{
    public static class ScreenshotHelper
    {
        public static byte[] TakeScreenshotAsBytes()
        {
            return AqualityServices.Browser.GetScreenshot();
        }

        public static string TakeScreenshotAsBase64()
        {
            return Convert.ToBase64String(TakeScreenshotAsBytes());
        }
    }
}
