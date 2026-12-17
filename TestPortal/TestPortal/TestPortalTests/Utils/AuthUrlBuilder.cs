using TestPortal.Framework.Constants;
using TestPortal.TestPortalTests.Constants;

namespace TestPortal.TestPortalTests.Utils
{
    public static class AuthUrlBuilder
    {
        public static string BuildWebUrl(string login, string password, string baseUrl)
        {
            var uri = new Uri(baseUrl);
            return $"{uri.Scheme}:{UrlConstants.UrlSeparator}{UrlConstants.UrlSeparator}{login}:{password}@{uri.Host}:{uri.Port}{UrlConstants.UrlSeparator}{WebEndpoints.WebPath}";
        }
    }
}
