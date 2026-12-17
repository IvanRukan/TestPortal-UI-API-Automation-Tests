using Aquality.Selenium.Core.Elements;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using TestPortal.TestPortalTests.Elements;
using TestPortal.TestPortalTests.Models.TestModels;

namespace TestPortal.TestPortalTests.Pages;

public class ProjectPage : Form
{
    private readonly Table<TestObject> testTable = new(By.XPath("//table[@class='table']"), "Test Table", ElementState.Displayed);

    public ProjectPage() : base(By.XPath("//*[contains(@role,'presentation')]"), "Project Page") { }

    public List<TestObject> GetTestsFromTable()
    {
        return testTable.GetRows();
    }

    protected IButton GetTestButton(string testName) => ElementFactory.GetButton(By.XPath($"//td//a[contains(text(),'{testName}')]"), $"{testName}");

    public void ClickTestFromTable(string testName) => GetTestButton(testName).Click();

    public bool IsTestDisplayed(string testName) => GetTestButton(testName).State.WaitForDisplayed();
}
