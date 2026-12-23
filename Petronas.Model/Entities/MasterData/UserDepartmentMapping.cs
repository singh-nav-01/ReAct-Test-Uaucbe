using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UserDepartmentMapping")]
    public class UserDepartmentMapping : MdEntityBase
    {
        public Guid UserId { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid EnterpriseId { get; set; }
    }
}
