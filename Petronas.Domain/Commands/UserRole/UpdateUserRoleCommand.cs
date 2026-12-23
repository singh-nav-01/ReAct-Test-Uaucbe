using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UserRole
{
    public class UpdateUserRoleCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string NumberOfUsers { get; set; }
    }
}
