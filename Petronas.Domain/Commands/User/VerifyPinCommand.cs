using Petronas.Core.Command;

namespace Petronas.Domain.Commands.User
{
    public class VerifyPinCommand : ICommand
    {
        public string Pin { get; set; }
    }
}
