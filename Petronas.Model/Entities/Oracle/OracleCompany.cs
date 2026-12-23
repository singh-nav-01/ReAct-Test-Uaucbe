using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("Company", Schema = "oracle")]
    public class OracleCompany : OracleEntityBase
    {
        [MaxLength(36)]
        public string Oid { get; set; }

        [MaxLength(255)]
        public string Name { get; set; }

        [MaxLength(512)]
        public string Description { get; set; }
    }
}
