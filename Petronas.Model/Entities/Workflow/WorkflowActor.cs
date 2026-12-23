using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowActor")]
    public class WorkflowActor : EntityBase
    {
        public Guid WorkflowConfigurationId { get; set; }

        [ForeignKey("WorkflowConfigurationId")]
        public virtual WorkflowConfiguration WorkflowConfiguration { get; set; }

        [StringLength(255)]
        public string Name { get; set; }

        public string Description { get; set; }

        public Guid? RoleId { get; set; }
        [ForeignKey("RoleId")]
        public virtual ApplicationRole Role { get; set; }

        [StringLength(255)]
        public string ParameterValue { get; set; }

        [StringLength(255)]
        public string CustomImplementation { get; set; }

        public bool IsFilterByMdEnterprise { get; set; }

        public virtual ICollection<WorkflowStateCommandAuthorize> WorkflowStateCommandAuthorizes { get; set; }

        public virtual ICollection<WorkflowStateControlAuthorize> WorkflowStateControlAuthorizes { get; set; }

        public virtual ICollection<WorkflowStateEmailAuthorize> WorkflowStateEmailAuthorizes { get; set; }

        public virtual ICollection<WorkflowStateTaskAuthorize> WorkflowStateTaskAuthorizes { get; set; }

    }
}
