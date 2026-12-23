using Petronas.Model.Entities.Workflow;
using System;

namespace Petronas.Model
{
    public class WorkflowBase : EntityBase, IWorkflowBase
    {
        public string Status { get; set; }
        public Guid WorkflowInstanceId { get; set; }
        public virtual WorkflowInstance WorkflowInstance { get; set; }
    }
}
