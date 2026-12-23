using Petronas.Model.Entities.Identity;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.MasterData
{
    [Table("RoleAccessRightMapping")]
    public class RoleAccessRightMapping : MdEntityBase
    {
        public Guid RoleId { get; set; }
        public Guid MDAccessRightId { get; set; }

        [ForeignKey("RoleId")]
        public virtual ApplicationRole Role { get; set; }

        [ForeignKey("MDAccessRightId")]
        public virtual MDAccessRight MDAccessRight { get; set; }
    }
}