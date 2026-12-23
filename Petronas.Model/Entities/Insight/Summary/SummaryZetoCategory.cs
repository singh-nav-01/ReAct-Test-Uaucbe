using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("ZetoCategory", Schema = "summary")]
    public class SummaryZetoCategory : SummaryEntityBase
    {
        [MaxLength(16)]
        public string Type { get; set; } // Entity | Activity | SpecLocation | People

        public string Name { get; set; }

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

        public Guid ZetoId { get; set; }
        [ForeignKey("ZetoId")]
        public virtual UAUCAnalyticZeto Zeto { get; set; }

        public bool IsStaff { get; set; }

        public string ZetoDescription { get; set; }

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
