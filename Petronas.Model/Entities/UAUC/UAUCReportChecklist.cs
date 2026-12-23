using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCReportChecklist")]
    [Serializable]
    public class UAUCReportChecklist : EntityBase
    {
        public Guid UAUCReportId { get; set; }

        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }

        public Guid ChecklistId { get; set; }
        [ForeignKey("ChecklistId")]
        public virtual MDCheckList Checklist { get; set; }

        public Guid? ParentChecklistId { get; set; } // For Insight query
        [ForeignKey("ParentChecklistId")]
        public virtual MDCheckList ParentChecklist { get; set; }

        public string Remark { get; set; }
    }
}
