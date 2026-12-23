using System;

namespace Petronas.Domain.Commands
{
    public class GetHazardPotentialIncidentCommand : InsightDashboardBaseCommand
    {
        public Guid? ParentChecklistId { get; set; }
        public string ParentChecklistName { get; set; }
        public int Limit { get; set; } = 4;
    }
}
