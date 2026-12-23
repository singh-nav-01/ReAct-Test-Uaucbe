using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCReportOtherResumptionAuthority")]
    [Serializable]
    public class UAUCReportOtherResumptionAuthority : EntityBase
    {
        public Guid UAUCReportId { get; set; }

        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }

        public string UserName { get; set; }

        [Required]
        public Guid UserId { get; set; }

        public Guid? DepartmentId { get; set; }
    }
}
