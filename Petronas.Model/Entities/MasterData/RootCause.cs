using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCRootCause")]
    public class RootCause : MdEntityBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
