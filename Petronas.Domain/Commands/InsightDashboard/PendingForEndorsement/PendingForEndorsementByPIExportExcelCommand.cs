using Petronas.Core.Common;

namespace Petronas.Domain.Commands
{
    public class PendingForEndorsementByPIExportExcelCommand : BaseExportExcelCommand
    {
        public string Category { get; set; } = Constant.UAUCInsight.PendingForEndorsementCategory.SWA; // SWA | Non-SWA
        public string PotentialIncidentCategory { get; set; }
    }
}
