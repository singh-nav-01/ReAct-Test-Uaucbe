using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDFindingCategory")]
    public class MDFindingCategory : MdEntityBase, ISingleEnterpriseBase
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public bool RequireLeastOneActionItem { get; set; }
        public bool ForOtherModules { get; set; }
        public int Sequence { get; set; }
        public bool? ForUAUC { get; set; }
        public Guid MDEnterpriseId { get; set; }
    }
}
