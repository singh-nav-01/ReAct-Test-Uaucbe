using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowStateControlAuthorize")]
    public class WorkflowStateControlAuthorize : EntityBase
    {
        public Guid WorkflowStateControlId { get; set; }
        [ForeignKey("WorkflowStateControlId")]
        public virtual WorkflowStateControl WorkflowStateControl { get; set; }

        public Guid WorkflowActorId { get; set; }
        [ForeignKey("WorkflowActorId")]
        public virtual WorkflowActor WorkflowActor { get; set; }
    }
}
