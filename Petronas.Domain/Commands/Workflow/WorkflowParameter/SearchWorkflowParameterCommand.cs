using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowParameter
{
    public class SearchWorkflowParameterCommand : SearchCommand
    {
        public Guid WorkflowConfigurationId { get; set; }
    }
}
