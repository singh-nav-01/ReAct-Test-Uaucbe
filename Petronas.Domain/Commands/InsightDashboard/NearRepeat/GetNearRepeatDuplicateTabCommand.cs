namespace Petronas.Domain.Commands
{
    public class GetNearRepeatDuplicateTabCommand : InsightDashboardBaseCommand
    {
        public string ParentChecklistName { get; set; }
        public string PotentialIncidentCategory { get; set; }
        public string PotentialIncidentCategory2 { get; set; }
    }
}
