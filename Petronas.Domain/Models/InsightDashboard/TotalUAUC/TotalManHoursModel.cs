using System;

namespace Petronas.Domain.Models
{
    public class TotalManHoursModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public Guid? OpuId { get; set; }
        public Guid? BuId { get; set; }

        public int TotalUnsafeAct { get; set; }
        public int TotalUnsafeCondition { get; set; }
        public int TotalSafeAct { get; set; }

        public decimal? TotalManhour { get; set; }

        public decimal? UaPer1000Manhours { get; set; }
        public decimal? UcPer1000Manhours { get; set; }
        public decimal? SaPer1000Manhours { get; set; }
    }
}
