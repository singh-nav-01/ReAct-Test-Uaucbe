using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowState
{
    public class CreateWorkflowStateViewModel
    {
        public Guid Id { get; set; }
        public string InternalName { get; set; }

        public string DisplayName { get; set; }

        public int Order { get; set; }
        public int DefaultMode { get; set; }
        public bool IsBegin { get; set; }

        public string CustomImplementation { get; set; }

        public Guid WorkflowConfigurationId { get; set; }
    }
}
