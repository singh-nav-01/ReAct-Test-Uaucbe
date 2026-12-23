using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDMobileVersion")]
    public class MDMobileVersion : MdEntityBase
    {
        public string Platform { get; set; }
        public string Version { get; set; }
        public string Type { get; set; }
    }
}
