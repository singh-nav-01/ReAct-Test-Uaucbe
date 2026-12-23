using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class GetUserInformationByUsernameCommand : ICommand
    {
        public string Username { get; set; }
        public string Email { get; set; }
    }
}