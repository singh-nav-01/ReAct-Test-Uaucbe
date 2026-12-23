using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("Priority")]
    [Serializable]
    public class Priority : MdEntityBase, ISingleEnterpriseBase
    {
        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        [MaxLength(50)]
        [DefaultValue("Active")]
        public string Status { get; set; }

        [MaxLength(255)]
        public string iHSE { get; set; }

        [MaxLength(255)]
        public string iHSEValue { get; set; }

        public string iHSEName { get; set; }

        [Required]
        public int Duration { get; set; }

        public string DurationCategory { get; set; }

        public Guid MDEnterpriseId { get; set; }

    }
}
