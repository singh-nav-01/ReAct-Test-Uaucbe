using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticManhours")]
    public class UAUCAnalyticManhour : EntityBase
    {
        public int Year { get; set; }
        public int Month { get; set; }

        public Guid? OpuId { get; set; }
        [ForeignKey("OpuId")]
        public virtual MDEnterprise Opu { get; set; }

        public Guid? BuId { get; set; }
        [ForeignKey("BuId")]
        public virtual MDEnterprise BU { get; set; }

        //public Guid? LocationId { get; set; }
        //[ForeignKey("LocationId")]
        //public virtual MDLocation Location { get; set; }

        public string HazardClassification { get; set; }

        public int UaucCount { get; set; }
        public int Manhours { get; set; }
        public float UaucPer1000Manhours { get; set; }
        //public int Manhours { get; set; }
        //public int Numberofworkers { get; set; }
        //public int UaucStaffRatiobyMonth { get; set; }
        //public int RemainingUauc { get; set; }
    }
}

