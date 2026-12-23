using System;

namespace Petronas.Data.Managers
{
    public class UserViewModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }

        public string CredentialSource { get; set; }
        public string UserRole { get; set; }

        public DateTime? LastLoginDate { get; set; }
        public Guid? DepartmentId { get; set; }
    }
}
