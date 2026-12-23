using System;

namespace Petronas.Domain.Commands
{
    public class SearchNearRepeatCommand : InsightDashboardSearchCommand
    {
        public string Observation { get; set; }

        // Potential Incident
        public Guid? ParentChecklistId { get; set; }
        public string ParentChecklistName { get; set; }
        public string PotentialIncidentCategory { get; set; }
        public string PotentialIncidentCategory2 { get; set; }
    }
}
