using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class CancelActionItemCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public string Remark { get; set; }
        public Guid CommandId { get; set; }
    }
}
