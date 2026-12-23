using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class UpdatePinCommand : ICommand
    {
        public string Pin { get; set; }
    }
}
