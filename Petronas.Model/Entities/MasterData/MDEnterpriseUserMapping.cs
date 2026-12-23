using Petronas.Model.Entities.Identity;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDEnterpriseUserMapping")]
    public class MDEnterpriseUserMapping : MdEntityBase
    {
        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public Guid MDEnterpriseId { get; set; }
        [ForeignKey("MDEnterpriseId")]
        public virtual MDEnterprise MDEnterprise { get; set; }
    }
}
