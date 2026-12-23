using Petronas.Core.Common;
using System;

namespace Petronas.Workflow.Model.ExecutionViewModel
{
    public class WorkflowStateCommandExecutionViewModel
    {
        public Guid WorkflowConfigurationId { get; set; }
        public string WorkflowConfigurationName { get; set; }
        public string CustomImplementation { get; set; }
        public Guid? NextStateId { get; set; }
        public bool IsAllowPermissionChecking { get; set; }
        public WorkflowTaskAction WorkflowTaskAction { get; set; }
    }
}
