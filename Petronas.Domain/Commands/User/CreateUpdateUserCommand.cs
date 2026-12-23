using System;
using System.Collections.Generic;
using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class CreateUpdateUserCommand : ICommand
    {
        public Guid Id { get; set; }
        public string CredentialSource { get; set; }
        public Guid? CredentialSourceId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystemAdmin { get; set; }
        public List<Guid> UserRoles { get; set; }
        public bool IsUserAdCreateNew { get; set; }
        public List<Guid> OpuIds { get; set; }
        public byte[] ThumbnailPhoto { get; set; }
        public string Pin { get; set; }

        public string CompanyOid { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? SuperiorLevel1 { get; set; }
        public Guid? SubDepartmentId { get; set; }

        public bool IsSelfRegistration { get; set; }

        #region superiorLevel1
        public string SuperiorLevel1UserName { get; set; }
        public string SuperiorLevel1DisplayName { get; set; }
        public string SuperiorLevel1Email { get; set; }
        public string SuperiorLevel1FirstName { get; set; }
        public string SuperiorLevel1LastName { get; set; }
        #endregion

        public bool IsDeleted { get; set; }
    }
}
