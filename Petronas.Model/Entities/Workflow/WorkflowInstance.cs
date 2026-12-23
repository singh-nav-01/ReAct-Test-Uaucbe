using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowInstance")]
    public class WorkflowInstance : EntityBase
    {
        public Guid RecordId { get; set; }

        public Guid WorkflowStateId { get; set; }
        [ForeignKey("WorkflowStateId")]
        public virtual WorkflowState WorkflowState { get; set; }
    }
}
