namespace Petronas.Domain.Commands
{
    public class SearchNearRepeatDuplicateCommand : InsightDashboardSearchCommand
    {
        public string Observation { get; set; }

        // Potential Incident
        public string ParentChecklistName { get; set; }
        public string PotentialIncidentCategory { get; set; }
        public string PotentialIncidentCategory2 { get; set; }
    }
}
