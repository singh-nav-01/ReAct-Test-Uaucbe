using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowStateEmail")]
    public class WorkflowStateEmail : EntityBase
    {
        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        [StringLength(255)]
        public string Subject { get; set; }

        public string Body { get; set; }

        [StringLength(255)]
        public string CustomImplementation { get; set; }

        public Guid? EmailTemplateId { get; set; }
        [ForeignKey("EmailTemplateId")]
        public virtual EmailTemplate EmailTemplate { get; set; }

        public Guid WorkflowStateId { get; set; }
        [ForeignKey("WorkflowStateId")]
        public virtual WorkflowState WorkflowState { get; set; }

        public virtual ICollection<WorkflowStateEmailAuthorize> WorkflowStateEmailAuthorizes { get; set; }
    }
}
