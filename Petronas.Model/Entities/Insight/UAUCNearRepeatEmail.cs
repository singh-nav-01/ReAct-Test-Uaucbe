using Petronas.Model.Entities.Identity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCNearRepeatEmail")]
    public class UAUCNearRepeatEmail : EntityBase
    {
        public DateTime Date { get; set; }

        public int? RID { get; set; }

        public string Observation { get; set; }

        public int? Duplicate { get; set; }

        public Guid? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual MDLocation Location { get; set; }

        public string CorrectionImmediateAction { get; set; }

        public string Reporter { get; set; }

        [MaxLength(255)]
        public string Email { get; set; }

        public Guid? SuperiorLevel1Id { get; set; }
        [ForeignKey("SuperiorLevel1Id")]
        public virtual ApplicationUser SuperiorLevel1 { get; set; }

        [MaxLength(255)]
        public string SuperiorEmail { get; set; }
    }
}

