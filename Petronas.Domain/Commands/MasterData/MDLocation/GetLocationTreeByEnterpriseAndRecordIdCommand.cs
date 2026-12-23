using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDLocation
{
    public class GetLocationTreeByEnterpriseAndRecordIdCommand : ICommand
    {
        public Guid? EnterpriseId { get; set; }
        public Guid? RecordId { get; set; }
        public string Type { get; set; }
        public bool IncludeInactive { get; set; }
    }
}
