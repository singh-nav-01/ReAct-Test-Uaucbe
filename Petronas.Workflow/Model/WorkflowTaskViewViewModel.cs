using System;

namespace Petronas.Workflow.Model
{
    public class WorkflowTaskViewViewModel
    {
        public Guid? CustomRecordId { get; set; }
        public string FullURL { get; set; }
        public string RequireAction { get; set; }
        public string Title { get; set; }
        public string From { get; set; }
        public string RecordStatus { get; set; }
        public string ReferenceNo { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime InsertedAt { get; set; }
    }
}
