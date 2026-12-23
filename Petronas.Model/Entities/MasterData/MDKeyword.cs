using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.MasterData
{
    [Table("MDKeyword")]
    public class MDKeyword : MdEntityBase
    {
        public string Name { get; set; }

        public string Type { get; set; }
        public virtual ICollection<MDKeywordMapping> MDKeywordMappings { get; set; }
    }
}
