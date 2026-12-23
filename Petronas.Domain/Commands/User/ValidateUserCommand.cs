using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class ValidateUserCommand : ICommand
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
