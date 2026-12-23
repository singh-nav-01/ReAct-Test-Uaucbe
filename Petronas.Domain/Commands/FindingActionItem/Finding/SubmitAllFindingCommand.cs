using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class SubmitAllFindingCommand : ICommand
    {
        public Guid UAUCReportId { get; set; }
    }
}
