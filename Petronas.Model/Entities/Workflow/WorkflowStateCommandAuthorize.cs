using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowStateCommandAuthorize")]
    public class WorkflowStateCommandAuthorize : EntityBase
    {
        public Guid WorkflowStateCommandId { get; set; }
        [ForeignKey("WorkflowStateCommandId")]
        public virtual WorkflowStateCommand WorkflowStateCommand { get; set; }

        public Guid WorkflowActorId { get; set; }
        [ForeignKey("WorkflowActorId")]
        public virtual WorkflowActor WorkflowActor { get; set; }
    }
}
