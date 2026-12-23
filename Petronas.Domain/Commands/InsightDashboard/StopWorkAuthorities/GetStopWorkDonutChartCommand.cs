using System;

namespace Petronas.Domain.Commands
{
    public class GetStopWorkDonutChartCommand : InsightDashboardBaseCommand
    {
        public string HazardClassification { get; set; }
        public Guid? LevelId { get; set; }
    }
}
