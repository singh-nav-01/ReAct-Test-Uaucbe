using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("EnumerationItem")]
    public class EnumerationItem : MdEntityBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Sequence { get; set; }
        public Guid EnumerationId { get; set; }
        [ForeignKey("EnumerationId")]
        public virtual Enumeration Enumeration { get; set; }
    }
}
