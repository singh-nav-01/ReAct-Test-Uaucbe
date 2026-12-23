using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.User
{
    public class CreateUserProfileCommand : ICommand
    {
        public Guid Id { get; set; }
        public string CredentialSource { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string UserRole { get; set; }
        public string IsSystemAdministrator { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}
