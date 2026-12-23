using Petronas.Core.Command;

namespace Petronas.Domain.Commands.UserRole
{
    public class GetAllUserRoleCommand : ICommand
    {
        public bool IsExceptAdmin { get; set; }
    }
}
