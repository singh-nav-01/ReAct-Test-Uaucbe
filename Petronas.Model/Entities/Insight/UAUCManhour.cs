using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCManhour")]
    public class UAUCManhour : EntityBase
    {
        public string ReportNo { get; set; }
        public byte Month { get; set; }
        public int Year { get; set; }
        public string Status { get; set; }
        public string Kpi { get; set; }
        public decimal? KpiValue { get; set; }

        public Guid? OpuId { get; set; }
        [ForeignKey("OpuId")]
        public virtual MDEnterprise Opu { get; set; }

        public Guid? BuId { get; set; }
        [ForeignKey("BuId")]
        public virtual MDEnterprise BU { get; set; }

        public DateTime MARSUpdatedAt { get; set; }
    }
}

