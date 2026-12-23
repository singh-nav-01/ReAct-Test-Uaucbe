using Petronas.Model.Entities.Identity;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("RoleGroupPropertyUserMapping")]
    public class RoleGroupPropertyUserMapping : MdEntityBase
    {
        public Guid UserId { get; set; }
        public Guid RoleGroupPropertyId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [ForeignKey("RoleGroupPropertyId")]
        public virtual MDRoleGroupProperty RoleGroupProperty { get; set; }
    }
}
