using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("Enumeration")]
    public class Enumeration : MdEntityBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public virtual ICollection<EnumerationItem> EnumerationItems { get; set; }
    }
}