using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    public class UsersExportTemplate
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CredentialSource { get; set; }
        public Guid? SuperiorLevel1Id { get; set; }
        public string SuperiorLevel1Name { get; set; }
        public string Pin { get; set; }
        public string IsActive { get; set; }
        public string IsUaucReporter { get; set; }
        public string IsUaucEndorser { get; set; }
        public string IsUaucViewer { get; set; }
        public string IsDueDateExtensionApprover { get; set; }
        public string IsOpuAdministrator { get; set; }
        public Guid? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public IEnumerable<string> ListUserRoles { get; set; }
        public IEnumerable<Guid> ListUserRoleIds { get; set; }
    }
}
