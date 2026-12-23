using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowStateCommand
{
    public class SearchWorkflowStateCommandCommand : SearchCommand
    {
        public Guid? WorkflowStateCommandId { get; set; }
        public Guid? WorkflowStateId { get; set; }
    }
}
