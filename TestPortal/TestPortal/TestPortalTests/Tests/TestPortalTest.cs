using Aquality.Selenium.Browsers;
using TestPortal.Framework.Tests;
using TestPortal.Framework.Utils;
using TestPortal.TestPortalTests.Constants;
using TestPortal.TestPortalTests.Models.RequestModels;
using TestPortal.TestPortalTests.Models.TestModels;
using TestPortal.TestPortalTests.Pages;
using TestPortal.TestPortalTests.Services;
using TestPortal.TestPortalTests.Utils;

namespace TestPortal.TestPortalTests.Tests;

public class TestPortalTest : BaseTest
{
    [SetUp]
    public void AuthUrl()
    {
        var webUrl = AuthUrlBuilder.BuildWebUrl(
            EnvProvider.User.Login,
            EnvProvider.User.Password,
            Configuration.ProjectConfig.BaseUrl);
            AqualityServices.Browser.Maximize();
            AqualityServices.Browser.GoTo(webUrl);
    }

    [Test]
    public async Task ReportingWebTest()
    {
        AqualityServices.Logger.Info("Шаг 1: Запрашиваем токен у api по варианту");
        var reportingWebService = new ReportingWebService();
        var tokenResponse = reportingWebService.GetTokenAsync().GetAwaiter().GetResult();
        Assert.That(tokenResponse.IsSuccessful, Is.True, $"Токен не удалось получить: {tokenResponse.StatusCode}");
        var token = tokenResponse.Data;
        Assert.That(token, Is.Not.Null.And.Not.Empty, "Токен не должен быть пустым");

        AqualityServices.Logger.Info("Шаг 2: Проходим авторизацию, выставляем куки, обновляем страницу, проверяем номер варианта");
        var homePage = new HomePage();
        Assert.That(homePage.State.WaitForDisplayed(), $"{homePage.Name} не отображается");
        CookieHelper.SetTokenCookie(token);
        AqualityServices.Browser.Driver.Navigate().Refresh();
        var version = homePage.GetVersion();
        Assert.That(version.Contains(TestDataProvider.TestData.Variant), Is.True, $"{TestDataProvider.TestData.Variant} не отображен на странице");

        AqualityServices.Logger.Info("Шаг 3: Переходим на страницу проекта, получаем тесты из UI и API, сравниваем их");
        var projectName = TestDataProvider.TestData.ProjectToOpen;
        var projectId = homePage.GetProjectId(projectName);
        homePage.ClickProjectButton(projectName);
        var projectPage = new ProjectPage();
        Assert.That(projectPage.State.WaitForDisplayed(), $"{projectPage.Name} не отображается");
        var uiTests = projectPage.GetTestsFromTable();
        var apiResponse = reportingWebService.GetTestsJsonAsync(projectId).GetAwaiter().GetResult();
        Assert.That(apiResponse.IsSuccessful, Is.True, $"Не удалось получить тесты из API: {apiResponse.StatusCode}");
        var allApiTests = apiResponse.GetDataOrThrow();
        var sortedApiTests = allApiTests.OrderByDescending(test => test.StartTime).ToList();
        Assert.That(sortedApiTests, Is.Ordered.Descending.By(nameof(TestObject.StartTime)), "API тесты должны быть отсортированы по StartTime по убыванию");
        Assert.That(uiTests, Is.SubsetOf(sortedApiTests), "UI тесты должны быть подмножеством API тестов");
        Assert.That(uiTests, Is.EqualTo(sortedApiTests.Take(uiTests.Count)), "UI тесты должны соответствовать первым N API тестам");

        AqualityServices.Logger.Info("Шаг 4: Возвращаемся на предыдущую страницу, добавляем новый проект, обновляем страницу и проверяем наличие");
        AqualityServices.Browser.Driver.Navigate().Back();
        Assert.That(homePage.State.WaitForDisplayed(), $"{homePage.Name} не отображается");
        homePage.ClickAddButton();
        var addProjectPage = new AddProjectPage();
        AqualityServices.Browser.Tabs().SwitchToLast();
        Assert.That(addProjectPage.State.WaitForDisplayed(), $"{addProjectPage.Name} не открылась");
        var newProjectName = RandomDataGenerator.
            RandomString(Configuration.ProjectConfig.Generation.TitleMinLength,
            Configuration.ProjectConfig.Generation.TitleMaxLength);
        addProjectPage.EnterProjectName(newProjectName);
        addProjectPage.ClickSaveButton();
        Assert.That(addProjectPage.WaitForSuccessToBeDisplayed(), "Проект не был сохранен не отображается");
        AqualityServices.Browser.Tabs().Close();
        AqualityServices.Browser.Tabs().SwitchToLast();
        Assert.That(addProjectPage.State.WaitForNotDisplayed(), $"{addProjectPage.Name} не закрылась");
        AqualityServices.Browser.Driver.Navigate().Refresh();
        Assert.That(homePage.IsProjectDisplayed(newProjectName), Is.True, $"{newProjectName} не отображен на странице");

        AqualityServices.Logger.Info("Шаг 5: Переходим на страницу проекта, добавляем тест через API (с логами и скриншотом), ждем появления");
        homePage.ClickProjectButton(newProjectName);
        Assert.That(projectPage.State.WaitForDisplayed(), $"{projectPage.Name} не отображается");
        var testName = $"{newProjectName}{DateTime.Now.Ticks}";
        var createRequest = new CreateTestRequest
        {
            SID = DateTime.Now.ToString(Formats.SidTimestamp),
            ProjectName = newProjectName,
            TestName = testName,
            MethodName = TestContext.CurrentContext.Test.Name,
            Env = Environment.MachineName
        };
        
        var testResponse = reportingWebService.PutTestAsync(createRequest).GetAwaiter().GetResult();
        Assert.That(testResponse.IsSuccessful, Is.True, $"Failed to create test: {testResponse.StatusCode}");
        long testId = testResponse.GetDataOrThrow();
        AqualityServices.Logger.Info($"Test created, ID = {testId}");
        var logRequest = new PutLogRequest
        {
            TestId = testId,
            Content = LogCaptureHelper.StopAndGetLogs(),
        };
        var logResponse = reportingWebService.PutLogAsync(logRequest).GetAwaiter().GetResult();
        Assert.That(logResponse.IsSuccessful, Is.True, $"Failed to put log: {logResponse.StatusCode}");

        var screenshotBase64 = ScreenshotHelper.TakeScreenshotAsBase64();
        var attachmentRequest = new PutAttachmentRequest
        {
            TestId = testId,
            ContentBase64 = screenshotBase64,
            ContentType = TestDataProvider.TestData.ScreenshotData.ContentType
        };
        var attachmentResponse = reportingWebService.PutAttachmentAsync(attachmentRequest).GetAwaiter().GetResult();
        Assert.That(attachmentResponse.IsSuccessful, Is.True, $"Не удалось добавить вложение: {attachmentResponse.StatusCode}");
        Assert.That(projectPage.IsTestDisplayed(testName), Is.True, $"Тест {testName} не отобразился на странице");

        AqualityServices.Logger.Info("Шаг 6: Переходим на страницу теста, сравниваем все данные.");
        projectPage.ClickTestFromTable(testName);
        var testPage = new TestPage();
        Assert.That(testPage.State.WaitForDisplayed(), $"{testPage.Name} не отображается");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(testPage.GetLogsText(), Is.Not.Null.And.Not.Empty, "Логи не отобразились на странице");
            Assert.That(createRequest.TestName, Is.EqualTo(testPage.GetTestNameText()), "Имена тестов не совпадает");
            Assert.That(createRequest.ProjectName, Is.EqualTo(testPage.GetProjectNameText()), "Имена проектов не совпадают");
            Assert.That(createRequest.MethodName, Is.EqualTo(testPage.GetTestMethodNameText()), "Имена методов не совпадают");
            Assert.That(createRequest.Env, Is.EqualTo(testPage.GetEnvText()), "Env не совпадают");
        }
        var sentScreenshotBytes = Convert.FromBase64String(screenshotBase64);
        var uiScreenshotBytes = testPage.GetScreenshotBytes();

        var sentHash = HashHelper.ComputeSha256(sentScreenshotBytes);
        var uiHash = HashHelper.ComputeSha256(uiScreenshotBytes);
        Assert.That(sentHash, Is.EqualTo(uiHash), "Скриншоты не совпадают");
    }
}
