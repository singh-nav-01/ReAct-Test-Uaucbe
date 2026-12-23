using Petronas.Model.Entities.Identity;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Workflow
{
    [Table("WorkflowTaskViewAuthorize")]
    public class WorkflowTaskViewAuthorize : EntityBase
    {
        public Guid WorkflowTaskViewId { get; set; }
        [ForeignKey("WorkflowTaskViewId")]
        public virtual WorkflowTaskView WorkflowTaskView { get; set; }

        public Guid? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public Guid? RoleId { get; set; }
        [ForeignKey("RoleId")]
        public virtual ApplicationRole Role { get; set; }

        public bool IsSendToRole { get; set; }
    }
}