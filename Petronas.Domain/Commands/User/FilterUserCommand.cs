using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.User
{
    public class FilterUserCommand : SearchCommand
    {
        public Guid? CredentialSourceId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool? IsSystemAdmin { get; set; }
        public List<Guid> UserRoles { get; set; }
        public bool IncludeDeleted { get; set; }
    }
}
