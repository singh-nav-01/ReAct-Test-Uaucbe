using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class CreatePinCommand : ICommand
    {
        public string Pin { get; set; }
    }
}
