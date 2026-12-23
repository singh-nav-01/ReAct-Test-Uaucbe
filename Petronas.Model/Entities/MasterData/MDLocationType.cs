using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDLocationType")]
    public class MDLocationType : MdEntityBase, ISingleEnterpriseBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid MDEnterpriseId { get; set; }
    }
}
