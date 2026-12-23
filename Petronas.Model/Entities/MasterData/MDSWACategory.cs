using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDSWACategory")]
    public class MDSWACategory : MdEntityBase, ISingleEnterpriseBase
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        public string Type { get; set; }

        public bool IsActive { get; set; }

        public Guid MDEnterpriseId { get; set; }

        public string ColorCode { get; set; }
    }
}
