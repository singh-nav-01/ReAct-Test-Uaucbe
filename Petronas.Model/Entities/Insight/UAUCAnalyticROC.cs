using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticROC")]
    public class UAUCAnalyticROC : EntityBase
    {
        public Guid OpuId { get; set; }
        [ForeignKey("OpuId")]
        public virtual MDEnterprise Opu { get; set; }

        public Guid? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual MDLocation Location { get; set; }

        public int? UAUCDailyClosedReport { get; set; }
        public int? UAUCWeeklyClosedReport { get; set; }
        public bool IsActionTaken { get; set; }
        public DateTime? InsertedDateDaily { get; set; }
        public float? PercentageClosedDaily { get; set; }
        public float? PercentageClosedWeekly { get; set; }
    }
}

