using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticPotentialIncident")]
    public class UAUCAnalyticPotentialIncident : EntityBase
    {
        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }
        public Guid? PotentialZetoId { get; set; }
        [ForeignKey("PotentialZetoId")]
        public virtual UAUCAnalyticZeto PotentialZeto { get; set; }
        public string DescTranslated { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ObservationDateTime { get; set; }
        public bool? IsNearMiss { get; set; }
        public string ReportNo { get; set; }
        public Guid? LocationId { get; set; }
        public string ExactLocation { get; set; }
        public string Observation { get; set; }
        public string HazardDescription { get; set; }
        public bool? IsUnsafeAct { get; set; }
        public bool? IsUnsafeCondition { get; set; }
        public string HazardClassification { get; set; }
        public string Checklist { get; set; }
        public string Status { get; set; }
        public Guid? BuId { get; set; }
        public string ActivityNames { get; set; }
        public string ParentChecklistNames { get; set; }
        public string IncidentCategory { get; set; }
        public Guid? OpuId { get; set; }
    }
}
