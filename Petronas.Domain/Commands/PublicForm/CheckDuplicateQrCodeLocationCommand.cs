using System;
using Petronas.Core.Command;

namespace Petronas.Domain.Commands
{
    public class CheckDuplicateQrCodeLocationCommand : ICommand
    {
        public Guid Id { get; set; }

        public Guid OpuId { get; set; }

        public Guid LocationId { get; set; }
    }
}
