using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class ActionItemSearchByFindingIdCommand : SearchCommand
    {
        public Guid FindingId { get; set; }
        public Guid Id { get; set; }
    }
}
