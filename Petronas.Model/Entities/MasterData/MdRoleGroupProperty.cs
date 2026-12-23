using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDRoleGroupProperty")]
    public class MDRoleGroupProperty : MdEntityBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid RoleId { get; set; }
        public Guid? MDEnterpriseId { get; set; }
        public Guid? MDLocationId { get; set; }

        [ForeignKey("RoleId")]
        public virtual ApplicationRole Role { get; set; }

        [ForeignKey("MDEnterpriseId")]
        public virtual MDEnterprise MdEnterprise { get; set; }

        [ForeignKey("MDLocationId")]
        public virtual MDLocation MdLocation { get; set; }

        public virtual ICollection<RoleGroupPropertyUserMapping> RoleGroupPropertyUserMappings { get; set; }
    }
}
