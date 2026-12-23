using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class GetByEmailCommand : ICommand
    {
        public string Email { get; set; }
    }
}
