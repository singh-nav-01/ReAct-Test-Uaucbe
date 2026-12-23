using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowHistory")]
    public class WorkflowHistory : EntityBase
    {
        public Guid RecordId { get; set; }
        public string CommandExecuted { get; set; }
        public string FromState { get; set; }
        public string ToState { get; set; }
        public string Remark { get; set; }
        public string WorkflowName { get; set; }
        public string ReferenceNumber { get; set; }
        public bool? IsMarkedAsDelete { get; set; }
        public bool? IsMarkedAsRead { get; set; }
    }
}
