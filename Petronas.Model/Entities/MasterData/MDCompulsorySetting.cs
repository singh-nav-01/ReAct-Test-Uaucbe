using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDCompulsorySetting")]
    public class MDCompulsorySetting : MdEntityBase
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public bool IsCompulsory { get; set; }
        public Guid? EnterpriseId { get; set; }
        [ForeignKey("EnterpriseId")]
        public virtual MDEnterprise MDEnterprise { get; set; }
    }
}
