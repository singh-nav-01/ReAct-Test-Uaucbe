using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDChecklist")]
    public class MDCheckList : MdEntityBase, ISingleEnterpriseBase
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        public string Type { get; set; }

        public string TypeLevel { get; set; }

        public Guid? ParentId { get; set; }

        public virtual MDCheckList Parent { get; set; }

        public Guid MDEnterpriseId { get; set; }

        public string ColorCode { get; set; }

        public Guid NewMdEnterpriseId { get; set; }

        public Guid? ParentEnterpriseChecklistId { get; set; }
        public string SapuraEnergyCategory { get; set; }
        public string VelestoCategory { get; set; }

        public virtual ICollection<MDCheckList> MDChecklists { get; set; }
    }
}
