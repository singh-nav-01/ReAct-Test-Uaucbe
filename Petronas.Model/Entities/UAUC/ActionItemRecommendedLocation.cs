using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("ActionItemRecommendedLocation")]
    [Serializable]
    public class ActionItemRecommendedLocation : EntityBase
    {
        public Guid ActionItemId { get; set; }

        [ForeignKey("ActionItemId")]
        public virtual ActionItem ActionItem { get; set; }

        public Guid LocationId { get; set; }

        public bool IsORCF { get; set; }
    }
}