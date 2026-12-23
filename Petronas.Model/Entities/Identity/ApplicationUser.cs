using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.Identity
{
    public class ApplicationUser : IdentityUser<Guid, ApplicationUserLogin, ApplicationUserRole, ApplicationUserClaim>, IMdEntityBase
    {
        [MaxLength(100)]
        public string FirstName { get; set; }

        [MaxLength(100)]
        public string LastName { get; set; }

        [MaxLength(255)]
        public string DisplayName { get; set; }

        public string Pin { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public byte[] ThumbnailPhoto { get; set; }

        public Guid? SuperiorLevel1 { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public Guid InsertedById { get; set; }

        public DateTime InsertedAt { get; set; }

        public Guid UpdatedById { get; set; }

        public DateTime UpdatedAt { get; set; }

        public Guid? CredentialSourceId { get; set; }
        [ForeignKey("CredentialSourceId")]
        public virtual CredentialSource CredentialSource { get; set; }

        [MaxLength(36)]
        public string CompanyOid { get; set; }

        [MaxLength(255)]
        public string OracleCompanyName { get; set; }

        public Guid? DepartmentId { get; set; } // Not Use
        [ForeignKey("DepartmentId")]
        public virtual MDLocation Department { get; set; }

        public Guid? LastLoginEnterpriseId { get; set; }

        public Guid? SubDepartmentId { get; set; }
        [ForeignKey("SubDepartmentId")]
        public virtual MDLocation SubDepartment { get; set; }

        public DateTime? LastActiveDate { get; set; }

        public virtual ICollection<MDEnterpriseUserMapping> MDEnterpriseUserMappings { get; set; }
        public virtual ICollection<RoleGroupPropertyUserMapping> RoleGroupPropertyUserMappings { get; set; }
        public virtual ICollection<FiveStarRatingSubmission> FiveStarRatingSubmissions { get; set; }
    }
}
