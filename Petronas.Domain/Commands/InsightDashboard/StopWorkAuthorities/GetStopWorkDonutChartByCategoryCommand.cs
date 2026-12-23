using System;

namespace Petronas.Domain.Commands
{
    public class GetStopWorkDonutChartByCategoryCommand : InsightDashboardBaseCommand
    {
        public string HazardClassification { get; set; }
        public Guid? LevelId { get; set; }
    }
}
