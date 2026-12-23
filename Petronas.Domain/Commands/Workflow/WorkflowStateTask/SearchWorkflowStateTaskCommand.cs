using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowStateTask
{
    public class SearchWorkflowStateTaskCommand : SearchCommand
    {
        public Guid? WorkflowStateId { get; set; }
    }
}
