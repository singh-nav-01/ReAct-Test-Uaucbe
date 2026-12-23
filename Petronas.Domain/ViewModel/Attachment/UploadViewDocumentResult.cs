using System.Net;

namespace Petronas.Domain.ViewModel.Attachment
{
    public class UploadViewDocumentResult
    {
        #region Properties

        public bool IsSuccessful => StatusCode == HttpStatusCode.OK || StatusCode == HttpStatusCode.Accepted;

        public string ErrorMessage { get; set; }

        public HttpStatusCode StatusCode { get; }

        #endregion

        #region Constructor

        public UploadViewDocumentResult(HttpStatusCode statusCode, string errorMessage)
        {
            StatusCode = statusCode;
            ErrorMessage = errorMessage;
        }

        #endregion
    }
}