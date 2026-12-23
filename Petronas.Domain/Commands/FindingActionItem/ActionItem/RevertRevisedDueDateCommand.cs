using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class RevertRevisedDueDateCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public Guid CommandId { get; set; }
        public string Remark { get; set; }
    }
}
