using Petronas.Core.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowControl")]
    public class WorkflowControl : EntityBase
    {
        public Guid WorkflowConfigurationId { get; set; }
        [ForeignKey("WorkflowConfigurationId")]
        public virtual WorkflowConfiguration WorkflowConfiguration { get; set; }

        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        public WorkflowControlType Type { get; set; }
        public virtual ICollection<WorkflowStateControl> WorkflowStateControls { get; set; }
    }
}
