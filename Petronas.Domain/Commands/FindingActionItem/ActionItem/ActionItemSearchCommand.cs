using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class ActionItemSearchCommand : SearchCommand
    {
        public Guid Id { get; set; }

        public Guid? UAUCReportId { get; set; }

        public Guid FindingId { get; set; }
    }
}
