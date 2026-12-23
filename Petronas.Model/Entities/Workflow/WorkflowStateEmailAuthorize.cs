using Petronas.Core.Common;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowStateEmailAuthorize")]
    public class WorkflowStateEmailAuthorize : EntityBase
    {
        public Guid WorkflowStateEmailId { get; set; }
        [ForeignKey("WorkflowStateEmailId")]
        public virtual WorkflowStateEmail WorkflowStateEmail { get; set; }

        public Guid WorkflowActorId { get; set; }
        [ForeignKey("WorkflowActorId")]
        public virtual WorkflowActor WorkflowActor { get; set; }

        public WorkflowEmailAuthorizeType Type { get; set; }
    }
}
