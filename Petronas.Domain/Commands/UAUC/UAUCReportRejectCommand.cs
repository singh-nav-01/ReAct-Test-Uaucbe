using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUC
{
    public class UAUCReportRejectCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public string Remark { get; set; }
        public Guid CommandId { get; set; }
        public List<string> Related { get; set; }
    }
}
