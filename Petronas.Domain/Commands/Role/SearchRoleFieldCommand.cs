using Petronas.Core.Command;

namespace Petronas.Domain.Commands.Role
{
    public class SearchRoleFieldCommand : SearchCommand, ICommand
    {
        public string RoleId { get; set; }
    }
}
