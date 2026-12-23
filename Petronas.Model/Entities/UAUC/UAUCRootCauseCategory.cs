using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCRootCauseCategory")]
    public class UAUCRootCauseCategory : EntityBase
    {
        public Guid UAUCReportId { get; set; }

        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }

        public string RootCause { get; set; }
        public string OthersRootCause { get; set; }
    }
}
