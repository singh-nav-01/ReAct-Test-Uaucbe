using Petronas.Core.Command;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.Role
{
    public class AssignFieldsToRoleCommand : ICommand
    {
        public string RoleId { get; set; }
        public List<string> Fields { get; set; }
    }
}
