using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowStateTaskAuthorize")]
    public class WorkflowStateTaskAuthorize : EntityBase
    {
        public Guid WorkflowStateTaskId { get; set; }
        [ForeignKey("WorkflowStateTaskId")]
        public virtual WorkflowStateTask WorkflowStateTask { get; set; }

        public Guid WorkflowActorId { get; set; }
        [ForeignKey("WorkflowActorId")]
        public virtual WorkflowActor WorkflowActor { get; set; }
    }
}
