using ApiMultiPartFormData.Models;
using Petronas.Core.Command;
using System.ComponentModel.DataAnnotations;

namespace Petronas.Domain.Commands.Attachment
{
    public class UploadViewDocumentCommand : ICommand
    {
        #region Properties

        /// <summary>
        ///     Template attachment that contains user data.
        /// </summary>
        [Required]
        public HttpFile Attachment { get; set; }

        /// <summary>
        /// Document Type
        /// </summary>
        [Required]
        public string DocumentType { get; set; }

        #endregion
    }
}
