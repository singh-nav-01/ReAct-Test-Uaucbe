using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Role
{
    public class CreateRoleCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool? IsActive { get; set; }
    }
}
