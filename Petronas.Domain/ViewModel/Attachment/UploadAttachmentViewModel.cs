using ApiMultiPartFormData.Models;
using System.ComponentModel.DataAnnotations;

namespace Petronas.Domain.ViewModel.Attachment
{
    public class UploadAttachmentViewModel
    {
        #region Properties

        [Required]
        public HttpFile Attachment { get; set; }

        public string DocumentName { get; set; }

        public string DocumentType { get; set; }

        public string ReferenceId { get; set; }

        public string ReferenceType { get; set; }


        #endregion
    }
}