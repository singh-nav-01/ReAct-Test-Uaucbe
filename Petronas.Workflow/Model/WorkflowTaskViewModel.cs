using System;

namespace Petronas.Workflow.Model
{
    public class WorkflowTaskViewModel
    {
        public string WorkflowName { get; set; }
        public string TaskInternalName { get; set; }
        public Guid RecordId { get; set; }
        public Guid UserId { get; set; }
        public string TaskStatus { get; set; }
        public string RequireAction { get; set; }
    }
}
