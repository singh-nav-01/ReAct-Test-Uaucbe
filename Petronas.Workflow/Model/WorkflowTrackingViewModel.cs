using System;

namespace Petronas.Workflow.Model
{
    public class WorkflowTrackingViewModel
    {
        public string ReferenceNumber { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedAtString { get; set; }
        public string ActionBy { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }
    }
}
