using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.UAUC
{
    [Table("UAUCReportActivities")]
    [Serializable]
    public class UAUCReportActivity : EntityBase
    {
        public Guid UAUCReportId { get; set; }
        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }

        public Guid ActivityId { get; set; }
        [ForeignKey("ActivityId")]
        public virtual MDActivity Activity { get; set; }
    }
}
