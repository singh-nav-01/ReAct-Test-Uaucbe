using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCIncident")]
    public class UAUCIncident : EntityBase
    {
        [MaxLength(255)]
        [Required]
        public string IncidentNo { get; set; }

        public string IncidentTitle { get; set; }

        public string IncidentDescription { get; set; }

        public string IncidentType { get; set; }

        public DateTime? IncidentDateTime { get; set; }

        public string LocationName { get; set; }

        public string OpuName { get; set; }

        public string Status { get; set; }

        public Guid? OpuId { get; set; }
        [ForeignKey("OpuId")]
        public virtual MDEnterprise Opu { get; set; }

        public string Source { get; set; }
    }
}

