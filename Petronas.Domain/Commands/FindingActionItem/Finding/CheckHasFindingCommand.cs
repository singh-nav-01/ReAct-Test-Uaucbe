using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class CheckHasFindingCommand : ICommand
    {
        public Guid UAUCReportId { get; set; }
    }
}
