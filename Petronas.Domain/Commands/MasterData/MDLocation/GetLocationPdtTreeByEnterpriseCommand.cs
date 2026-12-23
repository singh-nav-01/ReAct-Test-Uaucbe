using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDLocation
{
    public class GetLocationPdtTreeByEnterpriseCommand : ICommand
    {
        public Guid? EnterpriseId { get; set; }
        public string Type { get; set; }
        public bool IncludeInactive { get; set; }

        public bool IncludeLocationHome { get; set; }

        public bool IsFilterForUauc { get; set; }

        public Guid? UaucReportId { get; set; }
    }
}
