using System;

namespace Petronas.Domain.Commands
{
    public class GetHazardPotentialIncidentSubCategoryCommand : InsightDashboardBaseCommand
    {
        public string ParentChecklistName { get; set; }
        public Guid? ChecklistId { get; set; }
        public string ChecklistName { get; set; }
        public int Limit { get; set; } = 4;
    }
}
