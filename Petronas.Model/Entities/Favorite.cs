using Petronas.Model.Entities.Identity;
using System;
using System.ComponentModel.DataAnnotations.Schema;


namespace Petronas.Model.Entities
{
    [Table("Favorite")]
    public class Favorite : EntityBase
    {
        public Guid? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser Reporter { get; set; }

        //(LocationId or MdEnterpriseId)
        public Guid? FavoriteId { get; set; }
        public string NameDashboard { get; set; }
    }
}
