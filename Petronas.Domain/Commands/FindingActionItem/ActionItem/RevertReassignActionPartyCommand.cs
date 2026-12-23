using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class RevertReassignActionPartyCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public string Remark { get; set; }
        public Guid CommandId { get; set; }
    }
}
