using System;

namespace Petronas.Domain.Commands.Workflow.WorkflowActor
{
    public class SearchWorkflowActorCommand : SearchCommand
    {
        public Guid WorkflowConfigurationId { get; set; }
    }
}
