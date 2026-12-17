using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using TestPortal.TestPortalTests.Constants;
using TestPortal.TestPortalTests.Utils;

namespace TestPortal.TestPortalTests.Pages
{
    public class TestPage : Form
    {
        private readonly ILabel LogsText = ElementFactory.GetLabel(By.XPath("//*[*[contains(text(), 'Logs')]]//table//td"), "Logs");
        private readonly ILabel ProjectNameText = ElementFactory.GetLabel(By.XPath("//*[contains(text(),'Project name')]/following-sibling::*"), "Project Name");
        private readonly ILabel TestNameText = ElementFactory.GetLabel(By.XPath("//*[contains(text(),'Test name')]/following-sibling::*"), "Test Name");
        private readonly ILabel TestMethodNameText = ElementFactory.GetLabel(By.XPath("//*[contains(text(),'Test method name')]/following-sibling::*"), "Method Name");
        private readonly ILabel EnvText = ElementFactory.GetLabel(By.XPath("//*[contains(text(),'Env')]/following-sibling::*"), "Env");
        private const string ImgLocator = "//img[contains(@src,'data:image')]";

        public TestPage() : base(By.XPath("//*[contains(text(),'Logs')]"), "Test Page") { }

        public string GetLogsText() => LogsText.GetText();

        public string GetProjectNameText() => ProjectNameText.GetText();

        public string GetTestNameText() => TestNameText.GetText();

        public string GetTestMethodNameText() => TestMethodNameText.GetText();

        public string GetEnvText() => EnvText.GetText();

        public byte[] GetScreenshotBytes()
        {
            var expectedPrefix = $"data:{TestDataProvider.TestData.ScreenshotData.ContentType};base64,";
            var imgElement = ElementFactory.GetLabel(By.XPath(ImgLocator), "Screenshot");
            var src = imgElement.GetAttribute(HtmlAttributes.Src);

            if (string.IsNullOrEmpty(src) || !src.StartsWith(expectedPrefix))
            {
                throw new Exception("Screenshot not found or not in base64 format");
            }

            var base64 = src.Substring(expectedPrefix.Length);
            return Convert.FromBase64String(base64);
        }
    }
}
