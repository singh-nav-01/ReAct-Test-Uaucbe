using Petronas.Core.Command;

namespace Petronas.Domain.Commands.Role
{
    public class SearchRoleAssetCommand : SearchCommand, ICommand
    {
        public string RoleId { get; set; }
    }
}
