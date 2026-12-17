using TestPortal.Framework.Constants;
using TestPortal.TestPortalTests.Constants;

namespace TestPortal.Framework.Utils
{
    public static class UrlBuilder
    {
        public static string BuildApiUrl(params string[] segments)
        {
            var allSegments = new[] { ApiEndpoints.Api }.Concat(segments).ToArray();
            return string.Join(UrlConstants.UrlSeparator, allSegments);
        }
    }
}
