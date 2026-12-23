using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class SearchActionItemActionVerifierCommand : SearchCommand
    {
        public Guid? ActionItemId { get; set; }
    }
}
