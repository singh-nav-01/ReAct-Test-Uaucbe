using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    public class ActionVerifier : EntityBase
    {
        public Guid ActionItemId { get; set; }

        [ForeignKey("ActionItemId")]
        public virtual ActionItem ActionItem { get; set; }

        public string UserName { get; set; }

        public bool IsVerified { get; set; }

        public Guid? UserId { get; set; }

        public Guid? DepartmentId { get; set; }
    }
}
