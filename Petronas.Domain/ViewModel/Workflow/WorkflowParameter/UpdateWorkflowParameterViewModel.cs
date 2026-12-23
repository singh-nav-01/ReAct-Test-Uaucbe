using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowParameter
{
    public class UpdateWorkflowParameterViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CustomImplementation { get; set; }
        public Guid WorkflowConfigurationId { get; set; }
    }
}
