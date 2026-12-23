using Petronas.Model.Entities.Identity;
using Petronas.Model.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    public class UserTemplateUploadHistory : MdEntityBase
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
        /// Total records inside the template files.
        /// </summary>
        public int TotalRecords { get; set; }

        #endregion

        #region Relationships

        /// <summary>
        /// One user has many template, one template only belongs to one user.
        /// </summary>
        [ForeignKey(nameof(InsertedById))]
        public virtual ApplicationUser User { get; set; }

        #endregion
    }
}