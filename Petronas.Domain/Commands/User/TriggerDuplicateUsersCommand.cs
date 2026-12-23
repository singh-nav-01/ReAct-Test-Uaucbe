using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class TriggerDuplicateUsersCommand : ICommand
    {
        public bool isStaff { get; set; }
    }
}
