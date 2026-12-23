using Petronas.Model.Entities.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("CredentialSource")]
    public class CredentialSource : EntityBase
    {
        public string DomainName { get; set; }
        public string SsoDomain { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ConnectionString { get; set; }
        public virtual ICollection<ApplicationUser> AspNetUsers { get; set; }
    }
}
