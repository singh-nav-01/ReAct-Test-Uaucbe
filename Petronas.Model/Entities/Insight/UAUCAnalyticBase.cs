using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    public abstract class UAUCAnalyticBase : EntityBase
    {
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ObservationDateTime { get; set; }

        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }

        public Guid? PotentialZetoId { get; set; }
        [ForeignKey("PotentialZetoId")]
        public virtual UAUCAnalyticZeto PotentialZeto { get; set; }

        [Column(TypeName = "bigint")]
        public int? Rid { get; set; }

        public byte? Duplicate { get; set; } // 0, 1, 2
        public byte? UniquelyRejected { get; set; } // 0, 1, 2
        public bool? IsNearMiss { get; set; }
        //public DateTime? ClosingTime { get; set; }
        //public string DaysPending { get; set; }

        public string DescTranslated { get; set; }
        public byte? WordCount { get; set; } // TinyInt
        public byte? ElementCount { get; set; } // TinyInt
        public bool? PoorQuality { get; set; }
        public string LocationModified { get; set; }
        public string SiteModified { get; set; }
        public string LocLvl3 { get; set; }
        public string LocLvl4 { get; set; }
        public string OpuName { get; set; }
        public string BussUnit { get; set; }
    }
}
