using Petronas.Model.Entities.Identity;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.UAUC
{
    [Table("UAUCReportOtherObserver")]
    [Serializable]
    public class UAUCReportOtherObserver : EntityBase
    {
        public Guid UAUCReportId { get; set; }
        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }

        public string UserName { get; set; }

        public string DisplayName { get; set; }

        public Guid? DepartmentId { get; set; }

        public Guid? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public bool IsRegisterUser { get; set; }
    }
}
