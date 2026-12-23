using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDLocation
{
    public class GetLocationTreeByEnterpriseForUaucCommand : ICommand
    {
        public Guid? EnterpriseId { get; set; }
        public string Type { get; set; }
        public bool IncludeInactive { get; set; }
    }
}
