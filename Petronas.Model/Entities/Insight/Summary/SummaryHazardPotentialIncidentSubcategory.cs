using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("HazardPotentialIncidentSubcategory", Schema = "summary")]
    public class SummaryHazardPotentialIncidentSubcategory : SummaryEntityBase
    {
        public DateTime ObservationDateTime { get; set; }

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

        public Guid? ParentChecklistId { get; set; }
        [ForeignKey("ParentChecklistId")]
        public virtual MDCheckList ParentChecklist { get; set; }

        [StringLength(512)]
        public string ParentChecklistName { get; set; }

        [MaxLength(50)]
        public string HazardClassification { get; set; }

        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }

        public bool IsStaff { get; set; }

        public string LopcCategory { get; set; }
        public string FireCategory { get; set; }
        public string FireCauses { get; set; }
        public string LopcSubcategories { get; set; }

        public int ReportCount { get; set; }

        public Guid? SponsoringDepartmentId { get; set; }
        [ForeignKey("SponsoringDepartmentId")]
        public virtual MDLocation SponsoringDepartment { get; set; }

        [StringLength(4)]
        public string CompanyOid { get; set; }

        public Guid? SubDepartmentId { get; set; }
        [ForeignKey("SubDepartmentId")]
        public virtual MDLocation SubDepartment { get; set; }
    }
}
