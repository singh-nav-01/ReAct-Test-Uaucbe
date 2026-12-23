using Petronas.Core.Common;

namespace Petronas.Domain.Commands
{
    public class GetPendingForEndorsementByPILineChartCommand : InsightDashboardBaseCommand
    {
        public string Category { get; set; } = Constant.UAUCInsight.PendingForEndorsementCategory.SWA; // SWA | Non-SWA
    }
}
