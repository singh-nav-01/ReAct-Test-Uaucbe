using System;
using Petronas.Core.Command;

namespace Petronas.Domain.Commands
{
    public class GetQrCodeForPublicFormCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
