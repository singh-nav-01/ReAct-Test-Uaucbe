using System;

namespace Petronas.Core.Model
{
    public class WorkflowTaskEventGridModel
    {
        public string ApplicationName { get; set; }
        public string UserEmails { get; set; }

        public string Status { get; set; }
        public string Url { get; set; }
        public string RequireAction { get; set; }
        public string Title { get; set; }
        public string From { get; set; }
        public string ReferenceNo { get; set; }
        public DateTime? DueDate { get; set; }
        public Guid? ReferenceId { get; set; }
        public DateTime? InsertedAt { get; set; }
    }
}
