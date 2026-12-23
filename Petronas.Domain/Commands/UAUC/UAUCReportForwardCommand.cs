using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class UAUCReportForwardCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public Guid CommandId { get; set; }
    }
}
