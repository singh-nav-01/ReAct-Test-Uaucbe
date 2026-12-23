using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticRisk")]
    public class UAUCAnalyticRisk : EntityBase
    {
        public Guid OpuId { get; set; }
        [ForeignKey("OpuId")]
        public virtual MDEnterprise Opu { get; set; }

        public Guid? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual MDLocation Location { get; set; }

        public Guid? ChecklistId { get; set; }
        [ForeignKey("ChecklistId")]
        public virtual MDCheckList Checklist { get; set; }

        public DateTime Date { get; set; }

        public int? Count { get; set; }

        public float? Day30MA { get; set; }

        public float? Day30STD { get; set; }

        public float? LowerBand { get; set; }

        public float? UpperBand { get; set; }

        public int? Change { get; set; }

        public int? Above { get; set; }

        public int? High { get; set; }

        public int? Risk { get; set; }
    }
}
