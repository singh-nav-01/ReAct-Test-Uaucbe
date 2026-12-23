using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("OrganizationUnit", Schema = "oracle")]
    public class OracleOrganizationUnit : OracleEntityBase
    {
        [MaxLength(16)]
        public string Oid { get; set; }

        [MaxLength(255)]
        public string Name { get; set; }

        [MaxLength(512)]
        public string Description { get; set; }

        [MaxLength(64)]
        public string Attributes { get; set; }
    }
}
