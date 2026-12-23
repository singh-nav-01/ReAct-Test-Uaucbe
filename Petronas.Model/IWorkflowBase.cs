using Petronas.Model.Entities.Workflow;
using System;

namespace Petronas.Model
{
    public interface IWorkflowBase : IEntityBase
    {
        string Status { get; set; }
        Guid WorkflowInstanceId { get; set; }
        WorkflowInstance WorkflowInstance { get; set; }
    }
}