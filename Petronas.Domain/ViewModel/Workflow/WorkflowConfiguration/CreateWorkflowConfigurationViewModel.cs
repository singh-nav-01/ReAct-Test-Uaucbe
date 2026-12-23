using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration
{
    public class CreateWorkflowConfigurationViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
