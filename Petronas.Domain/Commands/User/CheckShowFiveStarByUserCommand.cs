using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class CheckShowFiveStarByUserCommand : ICommand
    {
        public string ProductName { get; set; }
        public string UserEmail { get; set; }
    }
}
