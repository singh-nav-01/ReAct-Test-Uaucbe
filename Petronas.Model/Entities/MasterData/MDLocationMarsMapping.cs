using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDLocationMarsMapping")]
    public class MDLocationMarsMapping : MdEntityBase
    {
        public Guid LocationId { get; set; }
        public string MappingIds { get; set; }
    }
}
