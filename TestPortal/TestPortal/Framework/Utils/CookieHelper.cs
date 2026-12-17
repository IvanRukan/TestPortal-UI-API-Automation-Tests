using OpenQA.Selenium;
using Aquality.Selenium.Browsers;
using TestPortal.Framework.Constants;

namespace TestPortal.Framework.Utils;

public static class CookieHelper
{
    public static void SetTokenCookie(string token)
    {
        AqualityServices.Browser.Driver.Manage().
            Cookies.AddCookie(new Cookie(CookieNames.TokenName, token));
    }
}
