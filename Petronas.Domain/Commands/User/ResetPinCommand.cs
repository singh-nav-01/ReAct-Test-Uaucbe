using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.User
{
    public class ResetPinCommand : ICommand
    {
        public Guid? UserId { get; set; }
        public string Pin { get; set; }
    }
}
