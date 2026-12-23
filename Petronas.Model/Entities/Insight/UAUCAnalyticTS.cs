using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticTS")]
    public class UAUCAnalyticTS : EntityBase
    {
        public Guid ParentChecklistId { get; set; }
        [ForeignKey("ParentChecklistId")]
        public virtual MDCheckList ParentChecklist { get; set; }

        public Guid OpuId { get; set; }
        [ForeignKey("OpuId")]
        public virtual MDEnterprise Opu { get; set; }

        public Guid? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual MDLocation Location { get; set; }

        public DateTime Date { get; set; }

        [StringLength(16)]
        public string TrendSpikesType { get; set; }

        public int UAUCCount { get; set; }
    }
}
