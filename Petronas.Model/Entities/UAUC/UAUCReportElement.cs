using Petronas.Model.Entities.MasterData;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.UAUC
{
    [Table("UAUCReportElement")]
    [Serializable]
    public class UAUCReportElement : EntityBase
    {
        public Guid UAUCReportId { get; set; }
        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }
        public string ElementName { get; set; }
        public string RootWord { get; set; }
        public Guid ElementId { get; set; }
        public virtual MDElement Element { get; set; }
    }
}
