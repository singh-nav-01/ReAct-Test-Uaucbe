using System;

namespace Petronas.Workflow.Model.ExecutionViewModel
{
    public class WorkflowStateExecutionViewModel
    {
        public Guid Id { get; set; }
        public Guid WorkflowConfigurationId { get; set; }
        public string DisplayName { get; set; }
        public string CustomImplementation { get; set; }
        public int DefaultMode { get; set; }
    }
}
