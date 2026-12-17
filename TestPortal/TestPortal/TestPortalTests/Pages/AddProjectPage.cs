using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace TestPortal.TestPortalTests.Pages;

public class AddProjectPage : Form
{
    private readonly ITextBox ProjectName = ElementFactory.GetTextBox(By.XPath("//*[contains(@id,'projectName')]"), "Project Name");
    private readonly IButton SaveButton = ElementFactory.GetButton(By.XPath("//*[contains(@type,'submit')]"), "Save");
    private readonly ILabel SaveSuccess = ElementFactory.GetLabel(By.XPath("//*[contains(@class,'success')]"), "Successfuly saved");
    private readonly ILabel Backdrop = ElementFactory.GetLabel(By.XPath("//*[contains(@class, 'backdrop')]"), "Backdrop");

    public AddProjectPage() : base(By.XPath("//*[contains(@id,'projectName')]"), "Add Project Page") { }

    public void EnterProjectName(string projectName) => ProjectName.ClearAndType(projectName);

    public void ClickSaveButton() => SaveButton.Click();

    public void CloseModal() => Backdrop.Click();

    public bool WaitForSuccessToBeDisplayed() => SaveSuccess.State.WaitForDisplayed();
}
