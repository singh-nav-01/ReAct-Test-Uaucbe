using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class UAUCReportConfirmCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public bool? IsHse { get; set; }
        public Guid CommandId { get; set; }
    }
}
