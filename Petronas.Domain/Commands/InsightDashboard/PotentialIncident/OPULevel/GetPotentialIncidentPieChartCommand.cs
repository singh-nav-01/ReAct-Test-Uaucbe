using System;

namespace Petronas.Domain.Commands
{
    public class GetPotentialIncidentPieChartCommand : InsightDashboardBaseCommand
    {
        public string Side { get; set; } // Left or Right
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string PotentialIncidentCategory { get; set; }
        public Guid? PotentialIncidentCategoryId { get; set; }
    }
}
