using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class ManHourViewModel
    {
        public string ReportNo { get; set; }
        public byte Month { get; set; }
        public int Year { get; set; }
        public string Status { get; set; }
        public string Kpi { get; set; }
        public decimal? KpiValue { get; set; }

        public string OpuName { get; set; }
        public string BuName { get; set; }
        public DateTime MARSUpdatedAt { get; set; }
    }
}
