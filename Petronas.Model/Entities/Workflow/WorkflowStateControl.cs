using Petronas.Core.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowStateControl")]
    public class WorkflowStateControl : EntityBase
    {
        public Guid WorkflowControlId { get; set; }
        [ForeignKey("WorkflowControlId")]
        public virtual WorkflowControl WorkflowControl { get; set; }

        public Guid WorkflowStateId { get; set; }
        [ForeignKey("WorkflowStateId")]
        public virtual WorkflowState WorkflowState { get; set; }

        public WorkflowControlAccessMode AccessMode { get; set; }

        [StringLength(255)]
        public string CustomImplementation { get; set; }

        public int Order { get; set; }
        public virtual ICollection<WorkflowStateControlAuthorize> WorkflowStateControlAuthorizes { get; set; }
    }
}
