using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class CheckAllFindingActionItemCloseCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public Guid CommandId { get; set; }
    }
}
