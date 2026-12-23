using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("Manhour", Schema = "summary")]
    public class SummaryManhour : SummaryEntityBase
    {
        public int Year { get; set; }
        public int Month { get; set; }

        public Guid? OpuId { get; set; }
        [ForeignKey("OpuId")]
        public virtual MDEnterprise Opu { get; set; }

        public bool IsStaff { get; set; }

        public Guid? BuId { get; set; }
        [ForeignKey("BuId")]
        public virtual MDEnterprise BU { get; set; }

        public int TotalUnsafeAct { get; set; }
        public int TotalUnsafeCondition { get; set; }
        public int TotalSafeAct { get; set; }

        public decimal? TotalManhour { get; set; }

        public decimal? UaPer1000Manhours { get; set; }
        public decimal? UcPer1000Manhours { get; set; }
        public decimal? SaPer1000Manhours { get; set; }
    }
}

