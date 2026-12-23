using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("NearMissRootCauseCategory")]
    [Serializable]
    public class NearMissRootCauseCategory : EntityBase
    {
        public Guid NearMissReportId { get; set; }

        [ForeignKey("NearMissReportId")]
        public virtual NearMissReport NearMissReport { get; set; }

        public Guid RootCauseId { get; set; }
    }
}