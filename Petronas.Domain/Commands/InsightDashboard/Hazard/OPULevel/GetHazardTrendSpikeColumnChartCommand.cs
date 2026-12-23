using System;

namespace Petronas.Domain.Commands
{
    public class GetHazardTrendSpikeColumnChartCommand : InsightDashboardBaseCommand
    {
        public Guid? ParentChecklistId { get; set; }
    }
}
