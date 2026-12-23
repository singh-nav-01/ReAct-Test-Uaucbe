using Petronas.Core.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowStateCommand")]
    public class WorkflowStateCommand : EntityBase
    {
        [StringLength(255)]
        public string InternalName { get; set; }

        [StringLength(255)]
        public string DisplayName { get; set; }

        [StringLength(255)]
        public string Description { get; set; }
        public int Order { get; set; }

        [StringLength(255)]
        public string VisibilityCustomScriptFunction { get; set; }

        public Guid? NextStateId { get; set; }
        [ForeignKey("NextStateId")]
        public virtual WorkflowState NextState { get; set; }

        [StringLength(255)]
        public string ActionCustomScriptFunction { get; set; }

        public WorkflowTaskAction WorkflowTaskAction { get; set; }

        public string CustomImplementation { get; set; }

        public bool IsAllowPermissionChecking { get; set; }

        public Guid WorkflowStateId { get; set; }
        [ForeignKey("WorkflowStateId")]
        public virtual WorkflowState WorkflowState { get; set; }

        public virtual ICollection<WorkflowStateCommandAuthorize> WorkflowStateCommandAuthorizes { get; set; }
    }
}
