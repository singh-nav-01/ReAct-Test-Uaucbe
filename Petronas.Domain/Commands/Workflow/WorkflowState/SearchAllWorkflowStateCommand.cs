using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowState
{
    public class SearchAllWorkflowStateCommand : SearchCommand
    {
        public Guid WorkflowConfigurationId { get; set; }
    }
}
