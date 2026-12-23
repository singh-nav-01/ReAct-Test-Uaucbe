using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("NearRepeatDetails", Schema = "summary")]
    public class SummaryNearRepeatDetails : SummaryEntityBase
    {
        public Guid? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual MDLocation Location { get; set; }

        public Guid OpuId { get; set; }
        [ForeignKey("OpuId")]
        public virtual MDEnterprise Opu { get; set; }

        public Guid? BuId { get; set; }
        [ForeignKey("BuId")]
        public virtual MDEnterprise BU { get; set; }

        #region Pd&T
        public Guid? LocationPdtId { get; set; }
        [ForeignKey("LocationPdtId")]
        public virtual MDLocation LocationPdt { get; set; }

        public Guid? OpuPdtId { get; set; }
        [ForeignKey("OpuPdtId")]
        public virtual MDEnterprise OpuPdt { get; set; }

        public Guid? BuPdtId { get; set; }
        [ForeignKey("BuPdtId")]
        public virtual MDEnterprise BuPdt { get; set; }
        #endregion

        public bool IsUnsafeAct { get; set; }
        public bool IsUnsafeCondition { get; set; }
        public bool IsSafeAct { get; set; }

        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }

        public bool IsStaff { get; set; }

        public string ParentChecklistIds { get; set; } // UAUC Insight - caculate. ex: ";ChecklistId1;ChecklistId2;"
        public string ParentChecklistNames { get; set; } // UAUC Insight - caculate. ex: ";Checklist1;Checklist2;"

        public string Observation { get; set; }

        public byte? Duplicate { get; set; } // 0, 1, 2

        public int ReportCount { get; set; }

        public Guid? SponsoringDepartmentId { get; set; }
        [ForeignKey("SponsoringDepartmentId")]
        public virtual MDLocation SponsoringDepartment { get; set; }

        [StringLength(4)]
        public string CompanyOid { get; set; }

        public Guid? SubDepartmentId { get; set; }
        [ForeignKey("SubDepartmentId")]
        public virtual MDLocation SubDepartment { get; set; }
        public string AiscObservationSource { get; set; }
    }
}
