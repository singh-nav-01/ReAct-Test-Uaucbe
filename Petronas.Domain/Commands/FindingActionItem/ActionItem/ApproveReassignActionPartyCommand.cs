using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class ApproveReassignActionPartyCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public Guid CommandId { get; set; }
    }
}
