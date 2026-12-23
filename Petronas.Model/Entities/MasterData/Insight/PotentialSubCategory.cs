using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("PotentialSubCategory")]
    public class PotentialSubCategory : EntityBase
    {
        public string Name { get; set; }
        public string ColorCode { get; set; }
    }
}
