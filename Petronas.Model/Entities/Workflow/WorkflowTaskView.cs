using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowTaskView")]
    public class WorkflowTaskView : EntityBase
    {
        public string TaskInternalName { get; set; }
        public Guid ViewedRecordId { get; set; }
        public Guid RecordId { get; set; }
        public string Url { get; set; }
        public string RequireAction { get; set; }
        public string Title { get; set; }
        public string From { get; set; }
        public string RecordStatus { get; set; }
        public string ReferenceNo { get; set; }
        public DateTime? DueDate { get; set; }
        public string Status { get; set; }
        public Guid MDEnterpriseId { get; set; }
        public string WorkflowName { get; set; }
        public virtual ICollection<WorkflowTaskViewAuthorize> WorkflowTaskViewAuthorizes { get; set; }
    }
}
