using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDLocation")]
    public class MDLocation : MdEntityBase
    {
        public string Name { get; set; }
        public string AcronymName { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public bool? IsOnShore { get; set; }
        public bool? IsPerformanceReportRequired { get; set; }
        public Guid? IntegratedLocationId { get; set; }
        public bool? IsHideForUAUC { get; set; }

        [StringLength(16)]
        public string ColorCode { get; set; }

        public Guid? LocationParentId { get; set; }
        [ForeignKey("LocationParentId")]
        public virtual MDLocation LocationParent { get; set; }

        public Guid LocationTypeId { get; set; }
        [ForeignKey("LocationTypeId")]
        public virtual MDLocationType LocationType { get; set; }

        public Guid MDEnterpriseId { get; set; }
        [ForeignKey("MDEnterpriseId")]
        public virtual MDEnterprise MDEnterprise { get; set; }

        public string EmailTenantCare { get; set; }

        public Guid? MDEnterprisePdtId { get; set; }
        [ForeignKey("MDEnterprisePdtId")]
        public virtual MDEnterprise OpuPdt { get; set; }

        public bool? IsProcessArea { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public virtual ICollection<MDRoleGroupProperty> MDRoleGroupProperties { get; set; }
    }
}
