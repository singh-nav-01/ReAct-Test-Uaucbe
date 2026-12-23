using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("NearRepeatObservation", Schema = "summary")]
    public class SummaryNearRepeatObservation : SummaryEntityBase
    {
        public Guid? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual MDLocation Location { get; set; }

        public Guid OpuId { get; set; }
        [ForeignKey("OpuId")]
        public virtual MDEnterprise Opu { get; set; }

        public Guid? BuId { get; set; }
        [ForeignKey("BuId")]
        public virtual MDEnterprise BU { get; set; }

        public Guid? ParentChecklistId { get; set; }
        [ForeignKey("ParentChecklistId")]
        public virtual MDCheckList ParentChecklist { get; set; }

        public string Observation { get; set; }

        public byte? Duplicate { get; set; } // 0, 1, 2
        public int ReportCount { get; set; }
    }
}
