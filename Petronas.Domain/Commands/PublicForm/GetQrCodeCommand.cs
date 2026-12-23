using System;
using Petronas.Core.Command;

namespace Petronas.Domain.Commands
{
    public class GetQrCodeCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
