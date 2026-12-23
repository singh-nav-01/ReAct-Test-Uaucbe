namespace Petronas.Domain.Commands
{
    public class SearchTopActivitiesCommand : InsightDashboardSearchCommand
    {
        public string Activity { get; set; }
        public string PotentialIncidentCategory { get; set; }
        public string PotentialIncidentCategory2 { get; set; }
    }
}
