using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class UAUCReportRevertCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public string Remark { get; set; }
        public Guid CommandId { get; set; }
    }
}
