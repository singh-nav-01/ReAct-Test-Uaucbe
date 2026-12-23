using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("MDTypeOfEmergencyResponse")]
    public class MDTypeOfEmergencyResponse : MdEntityBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
