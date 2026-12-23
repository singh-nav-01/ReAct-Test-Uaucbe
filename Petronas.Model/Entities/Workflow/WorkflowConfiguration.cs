using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowConfiguration")]
    public class WorkflowConfiguration : EntityBase
    {
        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        public virtual ICollection<WorkflowActor> WorkflowActors { get; set; }
        public virtual ICollection<WorkflowControl> WorkflowControls { get; set; }
        public virtual ICollection<WorkflowParameter> WorkflowParameters { get; set; }
        public virtual ICollection<WorkflowState> WorkflowStates { get; set; }
    }
}
