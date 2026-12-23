using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowStateControl
{
    public class SearchWorkflowStateControlCommand : SearchCommand
    {
        public Guid? WorkflowControlId { get; set; }
        public Guid? WorkflowStateId { get; set; }
    }
}
