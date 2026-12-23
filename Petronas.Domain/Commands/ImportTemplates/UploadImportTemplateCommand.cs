using ApiMultiPartFormData.Models;
using Petronas.Core.Command;
using System.ComponentModel.DataAnnotations;

namespace Petronas.Domain.Commands.ImportTemplates
{
    public class UploadImportTemplateCommand : ICommand
    {
        #region Properties

        /// <summary>
        ///     Template attachment that contains user data.
        /// </summary>
        [Required]
        public HttpFile Attachment { get; set; }

        /// <summary>
        /// What category will the template belong to.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Description of attachment.
        /// </summary>
        [Required]
        public string Description { get; set; }

        #endregion
    }
}