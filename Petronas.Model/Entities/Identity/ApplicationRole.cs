using Microsoft.AspNet.Identity.EntityFramework;
using Petronas.Model.Entities.MasterData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Identity
{
    public class ApplicationRole : IdentityRole<Guid, ApplicationUserRole>, IMdEntityBase
    {
        public string Description { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public Guid InsertedById { get; set; }
        [ForeignKey("InsertedById")]
        public virtual ApplicationUser InsertedBy { get; set; }

        public DateTime InsertedAt { get; set; }

        public Guid UpdatedById { get; set; }
        [ForeignKey("UpdatedById")]
        public virtual ApplicationUser UpdatedBy { get; set; }

        public DateTime UpdatedAt { get; set; }

        public virtual ICollection<MDAccessRight> MDAccessRights { get; set; }

        public virtual ICollection<MDRoleGroupProperty> MDRoleGroupProperties { get; set; }

        public virtual ICollection<RoleAccessRightMapping> RoleAccessRightMappings { get; set; }
    }
}
