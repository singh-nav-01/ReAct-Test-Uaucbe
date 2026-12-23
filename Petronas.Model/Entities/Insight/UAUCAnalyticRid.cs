using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticRid")]
    public class UAUCAnalyticRid : EntityBase
    {
        public Guid ReportId { get; set; }
        [ForeignKey("ReportId")]
        public virtual UAUCReport Report { get; set; }

        [Column(TypeName = "bigint")]
        public int? Rid { get; set; }
    }
}
