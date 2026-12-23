using Petronas.Workflow.Model;
using System;

namespace Petronas.Domain.ViewModel
{
    public class SubWorkflowReportViewModel : BaseWorkflowViewModel
    {
        public Guid WorkflowInstanceId { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string Remark { get; set; }
    }
}
