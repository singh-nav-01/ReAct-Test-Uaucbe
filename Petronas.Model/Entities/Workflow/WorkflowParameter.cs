using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowParameter")]
    public class WorkflowParameter : EntityBase
    {
        public Guid WorkflowConfigurationId { get; set; }
        [ForeignKey("WorkflowConfigurationId")]
        public virtual WorkflowConfiguration WorkflowConfiguration { get; set; }

        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        [StringLength(255)]
        public string CustomImplementation { get; set; }
    }
}
