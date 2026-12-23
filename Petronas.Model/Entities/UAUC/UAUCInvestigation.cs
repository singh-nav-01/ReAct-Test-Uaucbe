using Petronas.Model.NotMapping.HistoryTracking;
using System;
using System.ComponentModel.DataAnnotations.Schema;
namespace Petronas.Model.Entities
{
    [Logger("UAUCInvestigation")]
    [Table("UAUCInvestigation")]
    [Serializable]
    public class UAUCInvestigation : EntityBase, IHistoryTracker
    {
        public Guid UAUCReportId { get; set; }

        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }
        [Logger("Question")]
        public string Question { get; set; }
        [Logger("Answer")]
        public string Answer { get; set; }
        public int Order { get; set; }

        // History tracking
        [NotMapped]
        public string ObjectName
        {
            get
            {
                return $"Investigation {Order}";
            }
        }
        [NotMapped]
        public IHistoryTracker ParentObject
        {
            get
            {
                return UAUCReport;
            }
        }
    }
}
