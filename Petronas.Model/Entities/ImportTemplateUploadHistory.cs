using Petronas.Model.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace Petronas.Model.Entities
{
    public class ImportTemplateUploadHistory : MdEntityBase
    {
        #region Properties

        [Required]
        public string FileName { get; set; }

        [Required]
        public string MimeType { get; set; }

        [Required]
        public byte[] Content { get; set; }

        public string Error { get; set; }

        /// <summary>
        /// Template description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// What progress the template is being handled.
        /// </summary>
        public TemplateProgresses Progress { get; set; }

        /// <summary>
        /// Category of import template.
        /// </summary>
        public ImportTemplateCategories Category { get; set; }

        /// <summary>
        /// Total records inside the template files.
        /// </summary>
        public int TotalRecords { get; set; }

        public Guid? MDEnterpriseId { get; set; }

        #endregion
    }
}