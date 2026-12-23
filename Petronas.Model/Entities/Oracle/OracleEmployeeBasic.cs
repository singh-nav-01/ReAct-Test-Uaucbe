using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("EmployeeBasic", Schema = "oracle")]
    public class OracleEmployeeBasic : OracleEntityBase
    {
        [MaxLength(16)]
        public string Oid { get; set; }

        [MaxLength(255)]
        public string Title { get; set; }

        [MaxLength(128)]
        public string FirstName { get; set; }

        [MaxLength(128)]
        public string LastName { get; set; }

        [MaxLength(128)]
        public string MiddleName { get; set; }

        [MaxLength(255)]
        public string FullName { get; set; }

        [MaxLength(255)]
        public string ADUsername { get; set; }

        [MaxLength(255)]
        public string Email { get; set; }

        [MaxLength(16)]
        public string CompanyId { get; set; }

        [MaxLength(4)]
        public string CompanyOid { get; set; }

        [MaxLength(255)]
        public string CompanyName { get; set; }

        [MaxLength(16)]
        public string OrgUnitId { get; set; }

        [MaxLength(16)]
        public string OrgUnitOid { get; set; }

        [MaxLength(255)]
        public string OrgUnitName { get; set; }

        [MaxLength(16)]
        public string SuperiorId { get; set; }

        [MaxLength(16)]
        public string SuperiorOid { get; set; }

        [MaxLength(255)]
        public string SuperiorName { get; set; }

        [MaxLength(16)]
        public string DivisionCode { get; set; }

        [MaxLength(16)]
        public string DepartmentCode { get; set; }

        [MaxLength(16)]
        public string PositionOid { get; set; }

        [MaxLength(255)]
        public string PositionName { get; set; }

        [MaxLength(64)]
        public string PhoneNo { get; set; }
    }
}
