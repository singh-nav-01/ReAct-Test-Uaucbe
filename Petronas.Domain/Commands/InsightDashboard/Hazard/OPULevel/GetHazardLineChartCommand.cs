using System;

namespace Petronas.Domain.Commands
{
    public class GetHazardLineChartCommand : InsightDashboardBaseCommand
    {
        public Guid? ParentChecklistId { get; set; }
        public string ParentChecklistName { get; set; }
        public string HazardClassification { get; set; }
    }
}
