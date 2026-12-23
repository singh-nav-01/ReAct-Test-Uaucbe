using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowState")]
    public class WorkflowState : EntityBase
    {
        public Guid WorkflowConfigurationId { get; set; }
        [ForeignKey("WorkflowConfigurationId")]
        public virtual WorkflowConfiguration WorkflowConfiguration { get; set; }

        [StringLength(255)]
        public string InternalName { get; set; }

        [StringLength(255)]
        public string DisplayName { get; set; }

        public int Order { get; set; }

        public int DefaultMode { get; set; }
        public bool IsBegin { get; set; }
        public string CustomImplementation { get; set; }
        public virtual ICollection<WorkflowStateCommand> WorkflowStateCommands { get; set; }
        public virtual ICollection<WorkflowStateCommand> WorkflowRelatedStateCommands { get; set; }
        public virtual ICollection<WorkflowStateControl> WorkflowStateControls { get; set; }
        public virtual ICollection<WorkflowStateEmail> WorkflowStateEmails { get; set; }
        public virtual ICollection<WorkflowStateTask> WorkflowStateTasks { get; set; }
        public virtual ICollection<WorkflowInstance> WorkflowInstances { get; set; }
    }
}
