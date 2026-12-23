using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class SearchActionItemOtherActionPartyCommand : SearchCommand
    {
        public Guid? ActionItemId { get; set; }
    }
}
