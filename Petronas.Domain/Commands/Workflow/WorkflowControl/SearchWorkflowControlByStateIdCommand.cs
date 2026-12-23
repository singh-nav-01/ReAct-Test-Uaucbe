using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowControl
{
    public class SearchWorkflowControlByStateIdCommand : SearchCommand
    {
        public Guid WorkflowConfigurationId { get; set; }
        public Guid WorkflowStateId { get; set; }
    }
}
