using System.Net;

namespace Petronas.Domain.Models.ImportTemplates
{
    public class UploadImportTemplateResult
    {
        #region Properties

        public bool IsSuccessful => StatusCode == HttpStatusCode.OK || StatusCode == HttpStatusCode.Accepted;

        public string ErrorMessage { get; set; }

        public HttpStatusCode StatusCode { get; }

        #endregion

        #region Constructor

        public UploadImportTemplateResult(HttpStatusCode statusCode, string errorMessage)
        {
            StatusCode = statusCode;
            ErrorMessage = errorMessage;
        }

        #endregion
    }
}