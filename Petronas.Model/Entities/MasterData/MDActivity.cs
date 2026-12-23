using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDActivity")]
    public class MDActivity : MdEntityBase, ISingleEnterpriseBase
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public string TypeLevel { get; set; }

        public Guid MDEnterpriseId { get; set; }

        public Guid? ParentEnterpriseActivityId { get; set; }
    }
}
