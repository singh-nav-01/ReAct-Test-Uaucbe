using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDEnterprise")]
    public class MDEnterprise : MdEntityBase
    {
        public string Name { get; set; }
        public string AcronymName { get; set; }
        public int Order { get; set; }
        public string Description { get; set; }
        public string SHIELDValue { get; set; }

        public Guid? EnterpriseParentId { get; set; }
        [ForeignKey("EnterpriseParentId")]
        public virtual MDEnterprise EnterpriseParent { get; set; }

        public Guid EnterpriseTypeId { get; set; }
        [ForeignKey("EnterpriseTypeId")]
        public virtual EnumerationItem EnterpriseType { get; set; }

        public Guid? CountryId { get; set; }
        [ForeignKey("CountryId")]
        public virtual Country Country { get; set; }

        public bool? IsPerformanceReportRequired { get; set; }
        public bool? IsDomestic { get; set; }
        public Guid UhseTenantId { get; set; }

        public string ColorCode { get; set; }

        public bool? IsTenantCare { get; set; }

        public virtual QualityCheckingCriteria QualityCheckingCriteria { get; set; }

        public string EnterpriseByTypeMenu { get; set; }

        public virtual ICollection<MDCompulsorySetting> MdCompulsorySettings { get; set; }
        //public virtual ICollection<MDLocation> MDLocations { get; set; }
        public virtual ICollection<MDEnterpriseUserMapping> MdEnterpriseUserMappings { get; set; }
        public virtual ICollection<MDEnterprise> ChildEnterprises { get; set; }
    }
}
