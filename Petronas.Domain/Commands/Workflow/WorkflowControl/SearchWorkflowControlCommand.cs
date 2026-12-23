using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowControl
{
    public class SearchWorkflowControlCommand : SearchCommand
    {
        public Guid WorkflowConfigurationId { get; set; }
    }
}
