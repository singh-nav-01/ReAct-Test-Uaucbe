using Petronas.Core.Common;
using System.Linq;

namespace Petronas.Core.Helpers
{
    public static class StringFormatHelper
    {
        public static string RemoveTenant(string userName)
        {
            var user = userName;
            if (!string.IsNullOrWhiteSpace(userName))
            {
                //Split User(TenantName\UserName)
                var users = userName.Split(@"\".ToCharArray(), System.StringSplitOptions.RemoveEmptyEntries);
                if (users.Count() > 1)
                {
                    //Get user without Tenant Name
                    user = users[1];
                }
            }
            return user;
        }

        public static string AddCredentialSource(string userName)
        {
            return $@"{Constant.DefaultCredentialSource}\{userName}";
        }

        public static string GetErrorMessage(System.Exception ex)
        {
            while (ex.InnerException != null) ex = ex.InnerException;

            return ex.Message;
        }

        public static string GetFileType(string extension)
        {
            switch (extension)
            {
                case ".doc":
                    return "application/msword";
                case ".docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xlsx":
                    return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".txt":
                    return "text/plain";
                case ".pdf":
                    return "application/pdf";
                case ".JPEG":
                    return "image/jpeg";
                case ".jpg":
                    return "image/jpeg";
                case ".JPG":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".PNG":
                    return "image/jpeg";
                case ".rtf":
                    return "application/rtf";
                case ".pptx":
                    return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                case ".zip":
                    return "application/x-zip-compressed";
                default:
                    return "application/octet-stream";
            }
        }

        public static string GetDocumentType(string extension)
        {
            switch (extension)
            {
                case ".doc":
                    return "Others";
                case ".docx":
                    return "Others";
                case ".xlsx":
                    return "Others";
                case ".txt":
                    return "Others";
                case ".pdf":
                    return "Others";
                case ".JPEG":
                    return "Image";
                case ".jpg":
                    return "Image";
                case ".JPG":
                    return "Image";
                case ".png":
                    return "Image";
                case ".PNG":
                    return "Image";
                case ".rtf":
                    return "Others";
                case ".pptx":
                    return "Others";
                case ".zip":
                    return "Others";
                default:
                    return "Others";
            }
        }
    }
}
