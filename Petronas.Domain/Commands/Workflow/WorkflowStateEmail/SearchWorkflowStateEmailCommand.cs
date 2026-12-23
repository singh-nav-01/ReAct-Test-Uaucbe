using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowStateEmail
{
    public class SearchWorkflowStateEmailCommand : SearchCommand
    {
        public Guid? WorkflowStateId { get; set; }
    }
}
