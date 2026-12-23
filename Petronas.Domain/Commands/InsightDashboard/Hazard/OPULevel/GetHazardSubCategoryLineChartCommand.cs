using System;

namespace Petronas.Domain.Commands
{
    public class GetHazardSubCategoryLineChartCommand : InsightDashboardBaseCommand
    {
        public string ParentChecklistName { get; set; }
        public Guid? ChecklistId { get; set; }
        public string ChecklistName { get; set; }
        public string HazardClassification { get; set; }
    }
}
