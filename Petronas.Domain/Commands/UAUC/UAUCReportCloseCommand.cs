using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class UAUCReportCloseCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public Guid CommandId { get; set; }
        public string ClosureRemark { get; set; }
    }
}
