using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class UserResetPasswordCommand : ICommand
    {
        public string Email { get; set; }
        public string NewPassword { get; set; }
    }
}
