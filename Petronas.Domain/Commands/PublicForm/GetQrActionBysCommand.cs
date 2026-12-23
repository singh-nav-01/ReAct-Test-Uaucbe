using System;
using Petronas.Core.Command;

namespace Petronas.Domain.Commands
{
    public class GetQrActionBysCommand : ICommand
    {
        public Guid OpuId { get; set; }
    }
}
