using Petronas.Core.Common;

namespace Petronas.Domain.Commands
{
    public class SearchPendingForEndorsementByPICommand : InsightDashboardSearchCommand
    {
        public string Category { get; set; } = Constant.UAUCInsight.PendingForEndorsementCategory.SWA; // SWA | Non-SWA
        public string PotentialIncidentCategory { get; set; }
    }
}
