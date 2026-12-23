using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class FindingSearchCommand : SearchCommand
    {
        public Guid UAUCReportId { get; set; }

        public Guid Id { get; set; }
    }
}
