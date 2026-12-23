using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("ActionItemOtherActionParty")]
    [Serializable]
    public class ActionItemOtherActionParty : EntityBase
    {
        public Guid ActionItemId { get; set; }

        [ForeignKey("ActionItemId")]
        public virtual ActionItem ActionItem { get; set; }

        public string UserName { get; set; }
        [Required]
        public Guid UserId { get; set; }

        public Guid? DepartmentId { get; set; }
    }
}