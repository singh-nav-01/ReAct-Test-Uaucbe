using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class CheckHasActionItemCommand : ICommand
    {
        public Guid FindingId { get; set; }
    }
}
