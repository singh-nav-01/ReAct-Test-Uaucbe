using Petronas.Core.Common;

namespace Petronas.Core.Helpers
{
    public static class UrlHelper
    {
        private static readonly string ClientUrl = CommonHelper.GetAppSetting(Constant.Configuration.CLIENT_URL);

        public static string GetFullClientUrl(string relativePath)
        {
            var uriBase = string.IsNullOrEmpty(ClientUrl) ? string.Empty : ClientUrl.TrimEnd('/');
            var uriPath = string.IsNullOrEmpty(relativePath) ? string.Empty : relativePath.TrimStart('/');
            return $"{uriBase}/{uriPath}";
        }
    }
}
