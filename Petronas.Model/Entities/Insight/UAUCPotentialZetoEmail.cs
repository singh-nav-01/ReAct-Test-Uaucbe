using Petronas.Model.Entities.Identity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCPotentialZetoEmail")]
    public class UAUCPotentialZetoEmail : EntityBase
    {
        public Guid? PotentialZetoId { get; set; }
        [ForeignKey("PotentialZetoId")]
        public virtual UAUCAnalyticZeto PotentialZeto { get; set; }

        public string Observation { get; set; }

        public Guid? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual MDLocation Location { get; set; }

        public string CorrectionImmediateAction { get; set; }

        public Guid? ReporterId { get; set; }
        [ForeignKey("ReporterId")]
        public virtual ApplicationUser Reporter { get; set; }

        [MaxLength(255)]
        public string Email { get; set; }

        public Guid? SuperiorLevel1Id { get; set; }
        [ForeignKey("SuperiorLevel1Id")]
        public virtual ApplicationUser SuperiorLevel1 { get; set; }

        [MaxLength(255)]
        public string SuperiorEmail { get; set; }
    }
}

