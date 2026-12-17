using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using System.Text.RegularExpressions;
using TestPortal.TestPortalTests.Constants;

namespace TestPortal.TestPortalTests.Pages;

public class HomePage : Form
{
    private readonly ILabel VersionLabel = ElementFactory.GetLabel(By.XPath("//*[contains(text(),'Version')]"), "Version");
    private readonly IButton AddButton = ElementFactory.GetButton(By.XPath("//*[contains(@href,'add')]"), "Add");

    public HomePage() : base(By.XPath("//*[contains(@class,'panel-heading')]"), "Home Page") { }

    public string GetVersion() => VersionLabel.Text;

    protected IButton GetProjectButton(string projectName) => ElementFactory.GetButton(By.XPath($"//a[contains(text(),'{projectName}')]"), $"{projectName}");

    public void ClickProjectButton(string projectName) => GetProjectButton(projectName).Click();

    public string GetProjectId(string projectName)
    {
        var href = GetProjectButton(projectName).GetAttribute(HtmlAttributes.Href);

        if (string.IsNullOrEmpty(href))
        {
            throw new Exception($"{HtmlAttributes.Href} not found for project '{projectName}'");
        }

        var match = Regex.Match(href, RegularExpressions.ProjectIdTemplate);
        return match.Groups[RegexGroups.IdGroup].Value;
    }

    public void ClickAddButton() => AddButton.Click();

    public bool IsProjectDisplayed(string projectName) => GetProjectButton(projectName).State.WaitForDisplayed();
}
