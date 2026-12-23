using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UserRole
{
    public class CreateUserRoleCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string NumberOfUsers { get; set; }
    }
}
